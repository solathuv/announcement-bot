using AnnouncementBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnnouncementBot.Infrastructure.Persistence.Configurations
{
    public class AdminCategoryAccessConfiguration : IEntityTypeConfiguration<AdminCategoryAccess>
    {
        public void Configure(EntityTypeBuilder<AdminCategoryAccess> builder)
        {
            builder.ToTable("AdminCategoryAccesses");

            builder.HasKey(a => new { a.AdminId, a.CategoryId });
            // Составной ключ не даёт выдать одному админу доступ к категории дважды — защита на уровне БД, а не приложения

            builder.Property(a => a.AdminId);

            builder.HasOne<User>()
                .WithMany(u => u.AdminCategoryAccesses)
                .HasForeignKey(a => a.AdminId)
                // Права — производные от пользователя и категории: без них они не имеют смысла и удаляются вместе с владельцем
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne<Category>()
                .WithMany()
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
