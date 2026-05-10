using TaskManagement.Application.DTOs;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Services;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;
using Moq;
using FluentAssertions;
using Xunit;

namespace TaskManagement.Tests.Services;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repo = new();
    private readonly CategoryService           _sut;

    public CategoryServiceTests()
    {
        _sut = new CategoryService(_repo.Object);
    }

    [Fact]
    public async Task GetCategoriesAsync_ReturnsMappedDtos()
    {
        var categories = new List<Category>
        {
            new() { Id = Guid.NewGuid(), Name = "Work",    Color = "#6366f1" },
            new() { Id = Guid.NewGuid(), Name = "Personal", Color = "#22c55e" }
        };
        _repo.Setup(r => r.GetAllAsync(default)).ReturnsAsync(categories);

        var result = (await _sut.GetCategoriesAsync()).ToList();

        result.Should().HaveCount(2);
        result.Select(c => c.Name).Should().Contain("Work").And.Contain("Personal");
    }

    [Fact]
    public async Task GetCategoryByIdAsync_MissingId_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _repo.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Category?)null);

        var act = () => _sut.GetCategoryByIdAsync(id);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage($"*{id}*");
    }

    [Fact]
    public async Task CreateCategoryAsync_DuplicateName_ThrowsConflictException()
    {
        var dto = new CreateCategoryDto { Name = "Work", Color = "#000000" };
        _repo.Setup(r => r.NameExistsAsync("Work", default)).ReturnsAsync(true);

        var act = () => _sut.CreateCategoryAsync(dto);

        await act.Should().ThrowAsync<ConflictException>().WithMessage("*Work*");
    }

    [Fact]
    public async Task CreateCategoryAsync_ValidDto_ReturnsMappedDto()
    {
        var dto      = new CreateCategoryDto { Name = "  Health  ", Color = "#ef4444" };
        var created  = new Category { Id = Guid.NewGuid(), Name = "Health", Color = "#ef4444" };

        _repo.Setup(r => r.NameExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(false);
        _repo.Setup(r => r.CreateAsync(It.IsAny<Category>(), default)).ReturnsAsync(created);

        var result = await _sut.CreateCategoryAsync(dto);

        result.Name.Should().Be("Health");
        // Verify name was trimmed before persisting
        _repo.Verify(r => r.CreateAsync(
            It.Is<Category>(c => c.Name == "Health"), default), Times.Once);
    }
}
