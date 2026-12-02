namespace AnnouncementBot.Application.Common.Interfaces;

// Маркер для AuditLogBehavior: без него поведение не знает, какие запросы нужно писать в журнал
public interface IAuditableRequest
{
    long ActorId { get; }      
    string ActionName { get; } 
    string EntityName { get; } 
    // Метод, а не свойство: для новых сущностей ID становится известен только после сохранения
    string GetEntityId();      
    string? Details { get; }   
}