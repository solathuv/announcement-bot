namespace AnnouncementBot.Application.Common;

// Telegram HTML не поддерживает произвольную разметку, поэтому пользовательские символы нужно обезвредить до вставки в шаблон
public static class HtmlText
{
    public static string Escape(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        // Амперсанд заменяется первым, иначе экранированные символы будут обработаны повторно
        return text
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");
    }
}
