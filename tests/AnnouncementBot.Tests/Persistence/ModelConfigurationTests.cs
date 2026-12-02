using AnnouncementBot.Domain.Constraints;
using AnnouncementBot.Domain.Entities;
using AnnouncementBot.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Xunit;

namespace AnnouncementBot.Tests.Persistence;

public class ModelConfigurationTests
{
    private static IModel BuildModel()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=announcement_bot_tests;Username=test;Password=test")
            .Options;

        using var context = new AppDbContext(options);
        return context.Model;
    }

    [Theory]
    [InlineData(typeof(Category), nameof(Category.Name), FieldLimits.CategoryNameMaxLength, false)]
    [InlineData(typeof(Template), nameof(Template.Name), FieldLimits.TemplateNameMaxLength, false)]
    [InlineData(typeof(Template), nameof(Template.Text), FieldLimits.TemplateTextMaxLength, false)]
    [InlineData(typeof(Announcement), nameof(Announcement.Text), FieldLimits.AnnouncementTextMaxLength, false)]
    [InlineData(typeof(AdminRequest), nameof(AdminRequest.Details), FieldLimits.AdminRequestDetailsMaxLength, false)]
    [InlineData(typeof(AuditLog), nameof(AuditLog.Action), FieldLimits.AuditLogActionMaxLength, false)]
    [InlineData(typeof(AuditLog), nameof(AuditLog.EntityName), FieldLimits.AuditLogEntityNameMaxLength, false)]
    [InlineData(typeof(AuditLog), nameof(AuditLog.EntityId), FieldLimits.AuditLogEntityIdMaxLength, false)]
    [InlineData(typeof(AuditLog), nameof(AuditLog.Details), FieldLimits.AuditLogDetailsMaxLength, true)]
    [InlineData(typeof(User), nameof(User.UserName), FieldLimits.UserNameMaxLength, true)]
    public void Model_StringProperty_HasExpectedLengthAndNullability(
        Type entityType,
        string propertyName,
        int expectedMaxLength,
        bool expectedNullable)
    {
        var entity = BuildModel().FindEntityType(entityType);
        Assert.NotNull(entity);

        var property = entity.FindProperty(propertyName);
        Assert.NotNull(property);
        Assert.Equal(expectedMaxLength, property.GetMaxLength());
        Assert.Equal(expectedNullable, property.IsNullable);
    }

    [Fact]
    public void Model_CategoryName_HasUniqueIndex()
    {
        var index = BuildModel().FindEntityType(typeof(Category))!
            .GetIndexes()
            .Single(i => i.Properties.Select(p => p.Name).SequenceEqual([nameof(Category.Name)]));

        Assert.True(index.IsUnique);
    }

    [Fact]
    public void Model_Announcement_HasCreatedAtIndex()
    {
        var entity = BuildModel().FindEntityType(typeof(Announcement))!;

        Assert.Contains(entity.GetIndexes(),
            i => i.Properties.Select(p => p.Name).SequenceEqual([nameof(Announcement.CreatedAt)]));
    }

    [Fact]
    public void Model_AdminRequest_HasStatusCreatedAtIndex()
    {
        var entity = BuildModel().FindEntityType(typeof(AdminRequest))!;

        Assert.Contains(entity.GetIndexes(),
            i => i.Properties.Select(p => p.Name).SequenceEqual([nameof(AdminRequest.Status), nameof(AdminRequest.CreatedAt)]));
    }

    [Fact]
    public void Model_Subscription_HasCategoryIdIndex()
    {
        var entity = BuildModel().FindEntityType(typeof(Subscription))!;

        Assert.Contains(entity.GetIndexes(),
            i => i.Properties.Select(p => p.Name).SequenceEqual([nameof(Subscription.CategoryId)]));
    }

    [Fact]
    public void Model_AnnouncementCategory_DeleteBehaviorIsSetNull()
    {
        var entity = BuildModel().FindEntityType(typeof(Announcement))!;

        var foreignKey = entity.GetForeignKeys()
            .Single(fk => fk.Properties.Select(p => p.Name).SequenceEqual([nameof(Announcement.CategoryId)]));

        Assert.Equal(DeleteBehavior.SetNull, foreignKey.DeleteBehavior);
        Assert.All(foreignKey.Properties, property => Assert.True(property.IsNullable));
    }

    [Fact]
    public void Model_AllFieldLimitsArePositive()
    {
        Assert.All(
            typeof(FieldLimits)
                .GetFields()
                .Where(field => field.IsLiteral && field.FieldType == typeof(int)),
            field => Assert.True((int)field.GetRawConstantValue()! > 0));
    }
}
