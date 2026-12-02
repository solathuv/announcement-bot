using AnnouncementBot.Domain.Enums;

namespace AnnouncementBot.Application.DTOs;

// Плоская проекция заявки без навигационных свойств, чтобы не тянуть граф сущностей
public record PendingRequestDto(
    Guid Id,
    long RequesterId,
    AdminRequestType Type,
    string? Details,
    long? TargetId,
    DateTime CreatedAt);