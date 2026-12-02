using AnnouncementBot.Application;
using AnnouncementBot.Infrastructure;
using AnnouncementBot.Infrastructure.Configuration;
using AnnouncementBot.Infrastructure.Persistence;
using AnnouncementBot.Presentation.Telegram.FSM;
using AnnouncementBot.Presentation.Middlewares;
using AnnouncementBot.Presentation.Telegram;
using AnnouncementBot.Presentation.Telegram.Callbacks;
using AnnouncementBot.Presentation.Telegram.Callbacks.Interfaces;
using AnnouncementBot.Presentation.Telegram.Commands;
using AnnouncementBot.Presentation.Telegram.Commands.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Microsoft.Extensions.Configuration;

IHost host;
try
{
    host = Host.CreateDefaultBuilder(args)
        .ConfigureServices((context, services) =>
        {
        var botToken = context.Configuration
            .GetSection(BotConfiguration.SectionName)
            .Get<BotConfiguration>()!
            .Token;

        services.AddSingleton<ITelegramBotClient>(new TelegramBotClient(botToken));
        services.AddSingleton<IUpdateHandler, UpdateHandler>();
        services.AddSingleton<ConversationStateStorage>();

        services.AddHostedService<TelegramBotWorker>();

        services
            .AddApplication()
            .AddInfrastructure(context.Configuration, context.HostingEnvironment);

        // Порядок регистрации определяет вложенность цепочки: первый зарегистрированный становится самым внешним
        // Поэтому ExceptionHandling первым, чтобы ловить исключения всей цепочки, включая регистрацию и авторизацию
        // Middleware pipeline: ExceptionHandling → UserRegistration → Authorization
        services.AddScoped<IBotMiddleware, ExceptionHandlingMiddleware>();
        services.AddScoped<IBotMiddleware, UserRegistrationMiddleware>();
        services.AddScoped<IBotMiddleware, AuthorizationMiddleware>();

        // Все команды и callback-обработчики scoped: UpdateHandler открывает отдельный scope на каждый update,
        // поэтому DbContext и зависимости живут ровно в рамках одного события
        // Команды — все роли
        services.AddScoped<IBotCommand, StartCommand>();
        services.AddScoped<IBotCommand, CancelCommand>();
        services.AddScoped<IBotCommand, ProfileCommand>();
        services.AddScoped<IBotCommand, SubscribeCommand>();
        services.AddScoped<IBotCommand, ListAnnouncementCommand>();
        services.AddScoped<IBotCommand, AdminRequestCommand>();

        // Команды — Admin + SuperAdmin
        // Группировка отражает целевые роли, но реальную проверку прав выполняет AuthorizationMiddleware
        services.AddScoped<IBotCommand, MakeAnnouncementCommand>();
        services.AddScoped<IBotCommand, ListTemplateCommand>();
        services.AddScoped<IBotCommand, AddTemplateCommand>();
        services.AddScoped<IBotCommand, UpdateTemplateCommand>();
        services.AddScoped<IBotCommand, RemoveTemplateCommand>();

        // Команды — SuperAdmin
        // Управление категориями и администраторами намеренно вынесено отдельно: это самые опасные операции
        services.AddScoped<IBotCommand, AddCategoryCommand>();
        services.AddScoped<IBotCommand, UpdateCategoryCommand>();
        services.AddScoped<IBotCommand, RemoveCategoryCommand>();
        services.AddScoped<IBotCommand, ListCategoryCommand>();
        services.AddScoped<IBotCommand, ListAdminCommand>();
        services.AddScoped<IBotCommand, RemoveAdminCommand>();
        services.AddScoped<IBotCommand, ListAdminRequestsCommand>();

        // Callback handlers
        services.AddScoped<CallbackAuthorizationService>();
        services.AddScoped<ICallbackHandler, MakeAnnouncementCallbackHandler>();
        services.AddScoped<ICallbackHandler, SubscribeCallbackHandler>();
        services.AddScoped<ICallbackHandler, AdminRequestReviewCallbackHandler>();
        services.AddScoped<ICallbackHandler, CategoryCallbackHandler>();
        services.AddScoped<ICallbackHandler, AdminRemoveCallbackHandler>();
        services.AddScoped<ICallbackHandler, TemplateCallbackHandler>();
        })
        .Build();
}
catch (Exception ex)
{
    // Ошибки конфигурации и создания клиента Telegram не должны выглядеть как необработанное падение.
    Console.Error.WriteLine($"Запуск остановлен: {ex.Message}");
    return 1;
}

var logger = host.Services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
var environment = host.Services.GetRequiredService<IHostEnvironment>();
var databaseConfiguration = host.Services.GetRequiredService<DatabaseConfiguration>();

try
{
    // Явный режим миграции для CI/CD: приложение не запускает бота и завершает работу после обновления схемы.
    if (args.Contains("--migrate", StringComparer.OrdinalIgnoreCase))
    {
        await DatabaseInitializer.MigrateAsync(host.Services, logger);
        return 0;
    }

    // Без БД бот не может работать, поэтому ошибка подключения не проглатывается,
    // а завершает запуск с ненулевым кодом.
    await DatabaseInitializer.CheckConnectionAsync(host.Services, logger);

    // Автоматическая миграция допустима только в Development и только при явном флаге в конфигурации.
    if (environment.IsDevelopment() && databaseConfiguration.ApplyMigrationsOnStartup)
        await DatabaseInitializer.MigrateAsync(host.Services, logger);

    await host.RunAsync();
    return 0;
}
catch (Exception ex)
{
    // Сообщение не содержит строку подключения и пароль.
    Console.Error.WriteLine($"Запуск остановлен: {ex.Message}");
    return 1;
}
