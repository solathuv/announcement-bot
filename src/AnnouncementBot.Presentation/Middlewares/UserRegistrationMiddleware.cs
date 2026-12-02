using AnnouncementBot.Application.Commands.Users;
using MediatR;
using Telegram.Bot.Types;

namespace AnnouncementBot.Presentation.Middlewares;

public class UserRegistrationMiddleware : IBotMiddleware
{
    private readonly IMediator _mediator;

    public UserRegistrationMiddleware(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task InvokeAsync(Update update, Func<Task> next, CancellationToken ct)
    {
        // Пользователь создаётся/обновляется до авторизации: далее роль берётся из БД,
        // поэтому запись должна существовать даже для первого обращения
        var telegramUser = update.Message?.From ?? update.CallbackQuery?.From;

        if (telegramUser is not null)
        {
            // Метод идемпотентен: повторный вызов только актуализирует username
            await _mediator.Send(new EnsureUserExistsCommand(
                telegramUser.Id,
                telegramUser.Username), ct);
        }

        await next();
    }
}