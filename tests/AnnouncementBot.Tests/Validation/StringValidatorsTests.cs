using AnnouncementBot.Application.Commands.AdminRequests;
using AnnouncementBot.Application.Commands.Announcements;
using AnnouncementBot.Application.Commands.Categories;
using AnnouncementBot.Application.Commands.Templates;
using AnnouncementBot.Application.Commands.Users;
using AnnouncementBot.Application.Validators;
using AnnouncementBot.Domain.Constraints;
using AnnouncementBot.Domain.Enums;
using FluentValidation.TestHelper;
using Xunit;

namespace AnnouncementBot.Tests.Validation;

public class StringValidatorsTests
{
    private readonly AddCategoryCommandValidator _addCategory = new();
    private readonly UpdateCategoryCommandValidator _updateCategory = new();
    private readonly AddTemplateCommandValidator _addTemplate = new();
    private readonly UpdateTemplateCommandValidator _updateTemplate = new();
    private readonly CreateAnnouncementCommandValidator _createAnnouncement = new();
    private readonly CreateAdminRequestCommandValidator _createAdminRequest = new();
    private readonly HandleAdminRequestCommandValidator _handleAdminRequest = new();
    private readonly EnsureExistUserCommandValidator _ensureUser = new();

    [Theory]
    [InlineData("Новая категория")]
    [InlineData("Категория 🚀 с эмодзи")]
    [InlineData("Ünïcödé")]
    public void AddCategory_ValidName_Passes(string name)
    {
        var result = _addCategory.TestValidate(new AddCategoryCommand(name, 1));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void AddCategory_NullName_Fails()
    {
        var result = _addCategory.TestValidate(new AddCategoryCommand(null!, 1));

        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Fact]
    public void AddCategory_EmptyName_Fails()
    {
        var result = _addCategory.TestValidate(new AddCategoryCommand("", 1));

        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Fact]
    public void AddCategory_WhitespaceName_Fails()
    {
        var result = _addCategory.TestValidate(new AddCategoryCommand("   ", 1));

        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Fact]
    public void AddCategory_NameAtLimit_Passes()
    {
        var name = new string('а', FieldLimits.CategoryNameMaxLength);

        var result = _addCategory.TestValidate(new AddCategoryCommand(name, 1));

        result.ShouldNotHaveValidationErrorFor(command => command.Name);
    }

    [Fact]
    public void AddCategory_NameOverLimit_Fails()
    {
        var name = new string('а', FieldLimits.CategoryNameMaxLength + 1);

        var result = _addCategory.TestValidate(new AddCategoryCommand(name, 1));

        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Fact]
    public void AddCategory_NonPositiveCreator_Fails()
    {
        var result = _addCategory.TestValidate(new AddCategoryCommand("Категория", 0));

        result.ShouldHaveValidationErrorFor(command => command.CreatedById);
    }

    [Fact]
    public void UpdateCategory_WhitespaceName_Fails()
    {
        var result = _updateCategory.TestValidate(
            new UpdateCategoryCommand(Guid.NewGuid(), "   "));

        result.ShouldHaveValidationErrorFor(command => command.NewName);
    }

    [Fact]
    public void AddTemplate_ValidTextWithRussianAndUnicode_Passes()
    {
        var result = _addTemplate.TestValidate(
            new AddTemplateCommand("Шаблон", "Привет, мир! 🚀", 1));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void AddTemplate_WhitespaceName_Fails()
    {
        var result = _addTemplate.TestValidate(
            new AddTemplateCommand("   ", "Текст", 1));

        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Fact]
    public void AddTemplate_NameOverLimit_Fails()
    {
        var name = new string('a', FieldLimits.TemplateNameMaxLength + 1);

        var result = _addTemplate.TestValidate(
            new AddTemplateCommand(name, "Текст", 1));

        result.ShouldHaveValidationErrorFor(command => command.Name);
    }

    [Fact]
    public void AddTemplate_TextAtLimit_Passes()
    {
        var text = new string('т', FieldLimits.TemplateTextMaxLength);

        var result = _addTemplate.TestValidate(
            new AddTemplateCommand("Шаблон", text, 1));

        result.ShouldNotHaveValidationErrorFor(command => command.Text);
    }

    [Fact]
    public void AddTemplate_TextOverLimit_Fails()
    {
        var text = new string('т', FieldLimits.TemplateTextMaxLength + 1);

        var result = _addTemplate.TestValidate(
            new AddTemplateCommand("Шаблон", text, 1));

        result.ShouldHaveValidationErrorFor(command => command.Text);
    }

    [Fact]
    public void UpdateTemplate_NullFields_AreAllowed()
    {
        var result = _updateTemplate.TestValidate(
            new UpdateTemplateCommand(Guid.NewGuid(), null, null));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void UpdateTemplate_WhitespaceText_Fails()
    {
        var result = _updateTemplate.TestValidate(
            new UpdateTemplateCommand(Guid.NewGuid(), null, "   "));

        result.ShouldHaveValidationErrorFor(command => command.NewText);
    }

    [Fact]
    public void CreateAnnouncement_NullText_Fails()
    {
        var result = _createAnnouncement.TestValidate(
            new CreateAnnouncementCommand(null!, Guid.NewGuid(), 1));

        result.ShouldHaveValidationErrorFor(command => command.Text);
    }

    [Fact]
    public void CreateAnnouncement_TextAtLimit_Passes()
    {
        var text = new string('т', FieldLimits.AnnouncementTextMaxLength);

        var result = _createAnnouncement.TestValidate(
            new CreateAnnouncementCommand(text, Guid.NewGuid(), 1));

        result.ShouldNotHaveValidationErrorFor(command => command.Text);
    }

    [Fact]
    public void CreateAnnouncement_TextOverLimit_Fails()
    {
        var text = new string('т', FieldLimits.AnnouncementTextMaxLength + 1);

        var result = _createAnnouncement.TestValidate(
            new CreateAnnouncementCommand(text, Guid.NewGuid(), 1));

        result.ShouldHaveValidationErrorFor(command => command.Text);
    }

    [Fact]
    public void CreateAnnouncement_EmptyCategory_Fails()
    {
        var result = _createAnnouncement.TestValidate(
            new CreateAnnouncementCommand("Текст", Guid.Empty, 1));

        result.ShouldHaveValidationErrorFor(command => command.CategoryId);
    }

    [Fact]
    public void CreateAdminRequest_ReasonAtLimit_Passes()
    {
        var reason = new string('п', FieldLimits.AdminRequestDetailsMaxLength);

        var result = _createAdminRequest.TestValidate(
            new CreateAdminRequestCommand(1, AdminRequestType.Assignment, reason));

        result.ShouldNotHaveValidationErrorFor(command => command.Reason);
    }

    [Fact]
    public void CreateAdminRequest_ReasonOverLimit_Fails()
    {
        var reason = new string('п', FieldLimits.AdminRequestDetailsMaxLength + 1);

        var result = _createAdminRequest.TestValidate(
            new CreateAdminRequestCommand(1, AdminRequestType.Assignment, reason));

        result.ShouldHaveValidationErrorFor(command => command.Reason);
    }

    [Fact]
    public void CreateAdminRequest_WhitespaceReason_Fails()
    {
        var result = _createAdminRequest.TestValidate(
            new CreateAdminRequestCommand(1, AdminRequestType.Assignment, "   "));

        result.ShouldHaveValidationErrorFor(command => command.Reason);
    }

    [Fact]
    public void CreateAdminRequest_InvalidEnum_Fails()
    {
        var result = _createAdminRequest.TestValidate(
            new CreateAdminRequestCommand(1, (AdminRequestType)999, "Причина"));

        result.ShouldHaveValidationErrorFor(command => command.RequestType);
    }

    [Fact]
    public void CreateAdminRequest_ReassignmentWithoutTarget_Fails()
    {
        var result = _createAdminRequest.TestValidate(
            new CreateAdminRequestCommand(1, AdminRequestType.Reassignment, "Причина"));

        result.ShouldHaveValidationErrorFor(command => command.TargetId);
    }

    [Fact]
    public void HandleAdminRequest_CategoryNameAtLimit_Passes()
    {
        var name = new string('к', FieldLimits.CategoryNameMaxLength);

        var result = _handleAdminRequest.TestValidate(
            new HandleAdminRequestCommand(Guid.NewGuid(), 1, true, name));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void HandleAdminRequest_CategoryNameOverLimit_Fails()
    {
        var name = new string('к', FieldLimits.CategoryNameMaxLength + 1);

        var result = _handleAdminRequest.TestValidate(
            new HandleAdminRequestCommand(Guid.NewGuid(), 1, true, name));

        result.ShouldHaveValidationErrorFor(command => command.CategoryName);
    }

    [Fact]
    public void EnsureUser_NullUserName_IsAllowed()
    {
        var result = _ensureUser.TestValidate(new EnsureUserExistsCommand(1, null));

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void EnsureUser_EmptyUserName_Fails()
    {
        var result = _ensureUser.TestValidate(new EnsureUserExistsCommand(1, ""));

        result.ShouldHaveValidationErrorFor(command => command.UserName);
    }

    [Fact]
    public void EnsureUser_UserNameAtLimit_Passes()
    {
        var userName = new string('u', FieldLimits.UserNameMaxLength);

        var result = _ensureUser.TestValidate(new EnsureUserExistsCommand(1, userName));

        result.ShouldNotHaveValidationErrorFor(command => command.UserName);
    }

    [Fact]
    public void EnsureUser_UserNameOverLimit_Fails()
    {
        var userName = new string('u', FieldLimits.UserNameMaxLength + 1);

        var result = _ensureUser.TestValidate(new EnsureUserExistsCommand(1, userName));

        result.ShouldHaveValidationErrorFor(command => command.UserName);
    }
}
