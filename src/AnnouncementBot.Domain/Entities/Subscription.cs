
namespace AnnouncementBot.Domain.Entities
{
    public class Subscription
    {
        // Подписка задаётся парой пользователь-категория, поэтому отдельных Id и методов изменения нет
        public long UserId { get; private set; }
        public Guid CategoryId { get; private set; }
        public DateTime SubscribedAt {  get; private set; }

        // Пустой конструктор нужен EF Core для материализации, создавать сущность через него нельзя
        private Subscription() { }

        public Subscription(long userId, Guid categoryId)
        {
            UserId = userId;
            CategoryId = categoryId;
            SubscribedAt = DateTime.UtcNow;
        }
    }
}
