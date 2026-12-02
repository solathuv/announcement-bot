
namespace AnnouncementBot.Domain.Entities
{
    public class AdminCategoryAccess
    {
        // Связь неизменяема: доступ выдаётся созданием записи и снимается её удалением
        public long AdminId { get; private set; }
        public Guid CategoryId { get; private set; }

        // Пустой конструктор нужен EF Core для материализации, создавать сущность через него нельзя
        private AdminCategoryAccess() { }

        public AdminCategoryAccess(long adminId, Guid categoryId)
        {
            AdminId = adminId;
            CategoryId = categoryId;
        
        }

    }
}
