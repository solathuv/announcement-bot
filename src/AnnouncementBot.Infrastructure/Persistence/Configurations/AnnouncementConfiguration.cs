using AnnouncementBot.Domain.Constraints;
using AnnouncementBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnnouncementBot.Infrastructure.Persistence.Configurations;

public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
{
    public void Configure(EntityTypeBuilder<Announcement> builder)
    {
        builder.ToTable("Announcements");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.Text)
            .IsRequired()
            .HasMaxLength(FieldLimits.AnnouncementTextMaxLength);

        builder.Property(a => a.CreatedAt)
            .IsRequired();

        // Очистка выбирает объявления по дате создания, поэтому индекс нужен и для регулярной задачи.
        builder.HasIndex(a => a.CreatedAt);

        builder.HasOne<Category>()
            .WithMany()
            .HasForeignKey(a => a.CategoryId)
            .IsRequired(false)
            // Категория необязательна, а при её удалении объявление должно остаться в истории, поэтому SetNull, а не Cascade
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<Template>()
            .WithMany()
            .HasForeignKey(a => a.TemplateId)
            .IsRequired(false)
            // Шаблон — источник текста, а не владелец объявления: удаление шаблона не должно уносить уже разосланное
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<User>()
            .WithMany(u => u.Announcements)
            .HasForeignKey(a => a.CreatedById)
            // Автора удалять нельзя, пока за ним числятся объявления: это сохраняет историю и аудит
            .OnDelete(DeleteBehavior.Restrict);

        // Навигация привязана к backing field, чтобы доменная сущность не отдавала изменяемую коллекцию наружу
        builder.Navigation(a => a.DeliveryStatuses)
            .HasField("_deliveryStatuses");
    }
}
