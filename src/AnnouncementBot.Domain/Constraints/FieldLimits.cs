namespace AnnouncementBot.Domain.Constraints;

// Единый источник ограничений для прикладной валидации и EF Core.
// Значения выведены из лимитов Telegram и текущей схемы БД, поэтому менять их нужно вместе с миграцией.
public static class FieldLimits
{
    // Telegram принимает не более 4096 символов в одном сообщении.
    // В рассылке к тексту добавляется заголовок с названием категории, поэтому оставляем запас.
    public const int AnnouncementTextMaxLength = 4000;
    public const int TemplateTextMaxLength = 4000;

    // Название категории участвует в inline-кнопках и заголовке рассылки.
    public const int CategoryNameMaxLength = 100;
    public const int TemplateNameMaxLength = 100;

    // Ограничение Telegram на username.
    public const int UserNameMaxLength = 32;

    // Причина подачи заявки (AdminRequest.Details).
    public const int AdminRequestDetailsMaxLength = 500;

    // Служебные поля журнала аудита: формируются приложением и не должны разрастаться.
    public const int AuditLogActionMaxLength = 100;
    public const int AuditLogEntityNameMaxLength = 100;
    public const int AuditLogEntityIdMaxLength = 100;
    public const int AuditLogDetailsMaxLength = 2000;
}
