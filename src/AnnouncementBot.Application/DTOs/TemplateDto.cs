namespace AnnouncementBot.Application.DTOs;

// Только поля, нужные для показа шаблона: автор и служебные данные остаются внутри
public record TemplateDto(
    Guid Id,
    string Name,
    string Text);