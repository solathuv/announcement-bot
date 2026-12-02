using AnnouncementBot.Application.Common;
using AnnouncementBot.Presentation.Telegram.Commands.Interfaces;
using AnnouncementBot.Application.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace AnnouncementBot.Presentation.Telegram.Commands;

public class ListTemplateCommand : IBotCommand
{
    private readonly IServiceProvider _serviceProvider;

    public ListTemplateCommand(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public string Command => "/list_template";

    public async Task ExecuteAsync(ITelegramBotClient bot, Message message, CancellationToken ct)
    {
        var userId = message.From!.Id;

        using var scope = _serviceProvider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        // Запрос через MediatR, чтобы фильтрацию по администратору выполнял Application-слой, а не Presentation
        var templates = await mediator.Send(new GetAdminTemplateQuery(userId), ct);

        if (!templates.Any())
        {
            await bot.SendMessage(
                message.Chat.Id,
                "📭 Шаблоны отсутствуют.\n\nИспользуйте /add_template для создания.",
                parseMode: ParseMode.Html,
                cancellationToken: ct);
            return;
        }

        await bot.SendMessage(
            message.Chat.Id,
            $"📋 <b>Ваши шаблоны ({templates.Count}):</b>",
            parseMode: ParseMode.Html,
            cancellationToken: ct);

        // Каждый шаблон отдельным сообщением, иначе у всех кнопок удаления был бы один messageId
        foreach (var t in templates)
        {
            var keyboard = new InlineKeyboardMarkup(new[]
            {
                new[]
                {
                    InlineKeyboardButton.WithCallbackData("🗑 Удалить", $"tpl_del_sel:{t.Id}")
                }
            });

            await bot.SendMessage(
                message.Chat.Id,
                $"✨ <b>{HtmlText.Escape(t.Name)}</b>\n\n<code>{HtmlText.Escape(t.Text)}</code>",
                parseMode: ParseMode.Html,
                replyMarkup: keyboard,
                cancellationToken: ct);
        }
    }
}