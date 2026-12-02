using AnnouncementBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnnouncementBot.Infrastructure.Persistence.Configurations
{
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.ToTable("Subscriptions");

            builder.HasKey(a => new { a.UserId, a.CategoryId });
            // Одна подписка на пару пользователь-категория: дубликат невозможен без нарушения первичного ключа

            builder.Property(a => a.SubscribedAt)
                .IsRequired();

            // Рассылка выбирает подписчиков по категории, поэтому CategoryId нужен отдельный индекс.
            builder.HasIndex(a => a.CategoryId);

            builder.HasOne<User>()
                .WithMany(u => u.Subscriptions)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Category>()
                .WithMany()
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
