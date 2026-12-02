using AnnouncementBot.Domain.Constraints;
using AnnouncementBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnnouncementBot.Infrastructure.Persistence.Configurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                .HasMaxLength(FieldLimits.CategoryNameMaxLength)
                .IsRequired();

            builder.HasIndex(c => c.Name)
                // Уникальный индекс на имя: категории ищутся и создаются по названию, дубликаты должны отсекаться БД
                .IsUnique();
            builder.Property(c => c.CreatedAt)
                .IsRequired();
            
            builder.Property(c => c.CreatedById)
                .IsRequired();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.CreatedById)
                // Автор категории фиксируется для аудита, поэтому его удаление блокируется
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}