
namespace AnnouncementBot.Infrastructure.Configuration
{
    public sealed class SuperAdminConfiguration
    {
        public const string SectionName = "SuperAdmin";
        // Id супер-админа задаётся конфигом, а не записью в БД: он должен иметь доступ даже на пустой базе
        public long UserId { get; init; }
    }
}
