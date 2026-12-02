namespace AnnouncementBot.Application.Common.Interfaces;

// Позволяет запросу самому решить, нужна ли запись в аудит: результат зависит от того, изменилось ли что-то на самом деле
public interface IConditionalAudit
{
    // Решение принимается после выполнения handler, поэтому получает его результат
    bool ShouldAudit(object? result);
}
