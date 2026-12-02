namespace AnnouncementBot.Domain.Entities
{
    public class Announcement
    {
        // Состояние меняется только при создании, поэтому сеттеры закрыты
        public Guid Id { get; private set; }
        public string Text { get; private set; } = string.Empty;
        public Guid? CategoryId { get; private set; }
        public Guid? TemplateId { get; private set; }
        public long CreatedById { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Пустой конструктор нужен EF Core для материализации, создавать сущность через него нельзя
        private Announcement() { }

        // Статусы доставки принадлежат объявлению, снаружи их можно только читать
        private readonly List<DeliveryStatus> _deliveryStatuses = [];
        public IReadOnlyCollection<DeliveryStatus> DeliveryStatuses => _deliveryStatuses.AsReadOnly();

        // Шаблон необязателен: объявление можно написать вручную без шаблона
        public Announcement(string text, Guid categoryId,
            long createdById, Guid? templateId)
        {
            Text = text;
            CategoryId = categoryId;
            TemplateId = templateId;
            CreatedById = createdById;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
