namespace AnnouncementBot.Presentation.Telegram.FSM;

public class ConversationStateStorage
{
    // Состояние держится в памяти процесса: диалоги короткие, а переживать рестарт им не нужно —
    // после перезапуска пользователь просто начнёт сценарий заново
    private readonly Dictionary<long, IConversationState> _states = new();

    // Ключ — userId, а не chatId: у одного человека может быть несколько чатов,
    // но незавершённый диалог должен быть один
    public void Set(long userId, IConversationState state)
        => _states[userId] = state;

    public IConversationState? Get(long userId)
        => _states.TryGetValue(userId, out var state) ? state : null;

    public void Clear(long userId)
        => _states.Remove(userId);
}