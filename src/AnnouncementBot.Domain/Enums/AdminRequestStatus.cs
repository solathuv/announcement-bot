namespace AnnouncementBot.Domain.Enums
{
    public enum AdminRequestStatus
    {
        // Pending — заявка ждёт решения, Approved и Rejected — финальные статусы после проверки
        Pending = 0,
        Approved = 1,
        Rejected = 2,
    }
}
