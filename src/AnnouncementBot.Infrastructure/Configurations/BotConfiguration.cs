
namespace AnnouncementBot.Infrastructure.Configuration
{
    public sealed class BotConfiguration
    {
        // Имя секции задаётся рядом с моделью, чтобы привязка не разъезжалась с appsettings при переименовании
        public const string SectionName = "BotConfiguration";
        public string Token { get; init; } = string.Empty;
        // Интервал хранится строкой из конфигурации и разбирается в воркере с запасным значением, чтобы битое значение не роняло старт
        public string SenderInterval { get; set; } = "3";
    }
}
