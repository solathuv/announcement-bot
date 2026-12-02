using AnnouncementBot.Domain.Enums;

namespace AnnouncementBot.Domain.Entities
{
    public class DeliveryStatus
    {
        // Запись описывает доставку одного объявления одному пользователю, состояние меняется только методами
        public Guid Id { get; private set; }
        public Guid AnnouncementId { get; private set; }
        public long UserId { get; private set; }
        public DeliverySentStatus Status { get; private set; }
        public DeliveryErrorStatus ErrorStatus { get; private set; }
        public int RetryCount { get; private set; }
        public DateTime? LastAttemptAt { get; private set; }
        public DateTime? SentAt { get; private set; }
        // Токен аренды не даёт второму экземпляру бота забрать ту же доставку
        public Guid? LockToken { get; private set; }
        // После этого времени аренда считается просроченной и запись можно захватить заново
        public DateTime? LockedUntil { get; private set; }

        // Пустой конструктор нужен EF Core для материализации, создавать сущность через него нельзя
        private DeliveryStatus() { }

        public DeliveryStatus(Guid announcementId, long userId)
        {
            AnnouncementId = announcementId;
            UserId = userId;
            Status = DeliverySentStatus.Pending;
            ErrorStatus = DeliveryErrorStatus.None;
        }

        // Успешная отправка сбрасывает ошибку, чтобы повтор не унаследовал старый код
        public void MarkAsSent()
        {
            Status = DeliverySentStatus.Sent;
            ErrorStatus = DeliveryErrorStatus.None;
            SentAt = DateTime.UtcNow;
            LastAttemptAt = DateTime.UtcNow;
            ReleaseLock();
        }

        // Сетевой сбой не финальный: статус и счётчик попыток не меняем, чтобы доставку повторили
        public void MarkAsFailed(DeliveryErrorStatus errorStatus)
        {
            ErrorStatus = errorStatus;
            LastAttemptAt = DateTime.UtcNow;
            ReleaseLock();

            if (errorStatus == DeliveryErrorStatus.NetworkError)
                return;

            RetryCount++;
            Status = DeliverySentStatus.Failed;
        }

        // Аренда снимается вместе с завершением попытки, иначе строка останется недоступной до истечения срока
        public void ReleaseLock()
        {
            LockToken = null;
            LockedUntil = null;
        }
    }
}
