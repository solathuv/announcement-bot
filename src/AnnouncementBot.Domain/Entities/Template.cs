namespace AnnouncementBot.Domain.Entities
{
    public class Template
    {
        // Поля меняются только через методы, чтобы авторство и дата создания оставались неизменными
        public Guid Id { get; private set; }

        public string Name { get; private set; } = string.Empty;
        public string Text { get; private set; } = string.Empty;
        public long CreatedById { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Пустой конструктор нужен EF Core для материализации, создавать сущность через него нельзя
        private Template() { }

        public Template(string name, string text, long createdById)
        {
            Name = name;
            Text = text;
            CreatedById = createdById;
            CreatedAt = DateTime.UtcNow;
        }

        // Обновляем только содержимое шаблона, автора и дату создания не трогаем
        public void UpdateName(string name) => Name = name;
        public void UpdateText(string text) => Text = text;

    }
}
