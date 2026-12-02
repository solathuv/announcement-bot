namespace AnnouncementBot.Application.DTOs;

// Категория передаётся именем, а не ID: представлению не нужен доступ к репозиторию
public record AnnouncementDto(
    Guid Id,
    string Text,
    string CategoryName,
    DateTime CreatedAt);