namespace AnnouncementBot.Domain.Enums
{
    public enum DeliverySentStatus
    {
        // Pending — доставка ещё не выполнялась, Sent — успех, Failed — окончательная ошибка без повторов
        Pending = 0,
        Sent = 1,
        Failed = 2
    }
}
