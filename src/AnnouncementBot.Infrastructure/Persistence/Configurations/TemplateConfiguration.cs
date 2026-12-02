using AnnouncementBot.Domain.Constraints;
using AnnouncementBot.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnnouncementBot.Infrastructure.Persistence.Configurations
{
    public class TemplateConfiguration : IEntityTypeConfiguration<Template>
    {
        public void Configure(EntityTypeBuilder<Template> builder)
        {
            builder.ToTable("Templates");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(FieldLimits.TemplateNameMaxLength);

            builder.Property(t => t.Text)
                .IsRequired()
                .HasMaxLength(FieldLimits.TemplateTextMaxLength);

            builder.Property(t => t.CreatedAt)
                .IsRequired();

            builder.Property(t => t.CreatedById)
                .IsRequired();

            builder.HasOne<User>()
                .WithMany(u => u.Templates)
                .HasForeignKey(t => t.CreatedById)
                // Шаблон принадлежит автору, но удаление пользователя с шаблонами запрещено, чтобы не терять заготовки
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
