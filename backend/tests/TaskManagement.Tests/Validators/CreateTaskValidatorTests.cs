using FluentValidation.TestHelper;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Validators;
using TaskManagement.Domain.Enums;
using Xunit;

namespace TaskManagement.Tests.Validators;

public class CreateTaskValidatorTests
{
    private readonly CreateTaskValidator _validator = new();

    [Fact]
    public void ValidDto_PassesValidation()
    {
        var dto = new CreateTaskDto { Title = "Valid Task", Priority = Priority.Medium };
        _validator.TestValidate(dto).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyTitle_FailsValidation(string title)
    {
        var dto = new CreateTaskDto { Title = title };
        _validator.TestValidate(dto).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void TitleOver200Chars_FailsValidation()
    {
        var dto = new CreateTaskDto { Title = new string('A', 201) };
        _validator.TestValidate(dto).ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void DueDateInThePast_FailsValidation()
    {
        var dto = new CreateTaskDto
        {
            Title   = "Task",
            DueDate = DateTime.UtcNow.AddDays(-1)
        };
        _validator.TestValidate(dto).ShouldHaveValidationErrorFor(x => x.DueDate);
    }

    [Fact]
    public void DueDateInFuture_PassesValidation()
    {
        var dto = new CreateTaskDto
        {
            Title   = "Task",
            DueDate = DateTime.UtcNow.AddDays(1)
        };
        _validator.TestValidate(dto).ShouldNotHaveValidationErrorFor(x => x.DueDate);
    }
}
