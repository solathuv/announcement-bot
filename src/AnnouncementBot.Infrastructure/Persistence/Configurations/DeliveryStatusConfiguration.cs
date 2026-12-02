using AnnouncementBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnnouncementBot.Infrastructure.Persistence.Configurations;

public class DeliveryStatusConfiguration : IEntityTypeConfiguration<DeliveryStatus>
{
    public void Configure(EntityTypeBuilder<DeliveryStatus> builder)
    {
        builder.ToTable("DeliveryStatuses");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Status)
            // Статус доставки — enum в коде, но число в БД: так фильтры воркера по Pending/Failed работают по индексу
            .HasConversion<int>()
            .IsRequired();

        builder.Property(d => d.ErrorStatus)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(d => d.RetryCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(d => d.LastAttemptAt)
            .IsRequired(false);

        builder.Property(d => d.SentAt)
            .IsRequired(false);

        builder.Property(d => d.LockToken)
            .IsRequired(false);

        builder.Property(d => d.LockedUntil)
            .IsRequired(false);

        // Индекс обслуживает выборку очереди: статус, лимит попыток и проверка истёкшей аренды
        builder.HasIndex(d => new { d.Status, d.RetryCount, d.LockedUntil });

        builder.HasOne<Announcement>()
            .WithMany(a => a.DeliveryStatuses)
            .HasForeignKey(d => d.AnnouncementId)
            // Записи о доставке не нужны без самого объявления, поэтому чистятся каскадом вместе с ним
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<User>()
            .WithMany(u => u.DeliveryStatuses)
            .HasForeignKey(d => d.UserId)
            // Удаление получателя делает доставку бессмысленной, каскад избавляет от «висящих» строк
            .OnDelete(DeleteBehavior.Cascade);
    }
}
