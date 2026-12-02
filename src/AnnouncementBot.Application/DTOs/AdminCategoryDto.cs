namespace AnnouncementBot.Application.DTOs;

// Урезанная проекция категории: наружу не уходят служебные поля сущности
public record AdminCategoryDto(
    Guid Id,
    string Name);