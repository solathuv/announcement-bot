using AnnouncementBot.Domain.Constraints;
using AnnouncementBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnnouncementBot.Infrastructure.Persistence.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Action)
            // Ограничения длины держат таблицу логов компактной и не дают случайно записать туда произвольный текст
            .HasMaxLength(FieldLimits.AuditLogActionMaxLength)
            .IsRequired();

        builder.Property(a => a.EntityName)
            .HasMaxLength(FieldLimits.AuditLogEntityNameMaxLength)
            .IsRequired();

        builder.Property(a => a.EntityId)
            .HasMaxLength(FieldLimits.AuditLogEntityIdMaxLength)
            .IsRequired();

        builder.Property(a => a.Details)
            .HasMaxLength(FieldLimits.AuditLogDetailsMaxLength)
            .IsRequired(false);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        builder.HasOne<User>()
            .WithMany(u => u.AuditLogs)
            .HasForeignKey(a => a.UserId)
            // Логи аудита не должны исчезать вместе с пользователем — иначе пропадёт история действий
            .OnDelete(DeleteBehavior.Restrict);
    }
}