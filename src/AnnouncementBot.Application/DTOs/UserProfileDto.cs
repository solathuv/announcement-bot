using AnnouncementBot.Domain.Enums;

namespace AnnouncementBot.Application.DTOs;

// Категории уже объединены по роли, чтобы вызывающий код не разбирался в доступах и подписках
public record UserProfileDto(
    long UserId,
    string? UserName,
    UserRole Role,
    List<string> AccessibleOrSubscribedCategories);