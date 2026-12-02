namespace AnnouncementBot.Domain.Enums
{
    public enum UserRole
    {
        // Порядок важен: проверки прав сравнивают роли через >=, поэтому значения идут от младшей к старшей
        User = 0,
        Admin = 1,
        SuperAdmin = 2
    }
}
