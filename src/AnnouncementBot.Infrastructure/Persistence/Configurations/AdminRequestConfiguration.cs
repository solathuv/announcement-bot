using AnnouncementBot.Domain.Constraints;
using AnnouncementBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnnouncementBot.Infrastructure.Persistence.Configurations;

public class AdminRequestConfiguration : IEntityTypeConfiguration<AdminRequest>
{
    public void Configure(EntityTypeBuilder<AdminRequest> builder)
    {
        builder.ToTable("AdminRequests");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Type)
            // Enum хранится числом: так значения не зависят от переименования констант и сравнение идёт по индексу
            .HasConversion<int>()
            .IsRequired();

        builder.Property(a => a.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(a => a.Details)
            .IsRequired()
            .HasMaxLength(FieldLimits.AdminRequestDetailsMaxLength);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        // Список ожидающих заявок фильтруется по статусу и сортируется по дате создания.
        builder.HasIndex(a => new { a.Status, a.CreatedAt });

        builder.Property(a => a.ReviewedAt)
            .IsRequired(false);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(a => a.RequesterId)
            // Заявка — часть истории модерации, поэтому пользователя нельзя удалить, пока на нём висят заявки
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(a => a.TargetId)
            .IsRequired(false)
            // Целевой пользователь тоже не должен исчезать вместе с заявкой, иначе потеряется предмет рассмотрения
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(a => a.ReviewedById)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}