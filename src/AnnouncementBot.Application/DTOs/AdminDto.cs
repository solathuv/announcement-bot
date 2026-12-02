using AnnouncementBot.Domain.Enums;

namespace AnnouncementBot.Application.DTOs;

// Неизменяемый снимок для списка админов: UI не должен зависеть от структуры сущности User
public record AdminDto(long Id, string? UserName, UserRole Role);
