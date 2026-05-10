using TaskManagement.Application.DTOs;
using TaskManagement.Application.Exceptions;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<CategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        return categories.Select(MapToDto);
    }

    public async Task<CategoryDto> GetCategoryByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Category", id);

        return MapToDto(category);
    }

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var nameExists = await _categoryRepository.NameExistsAsync(dto.Name, cancellationToken);
        if (nameExists)
            throw new ConflictException($"A category with the name '{dto.Name}' already exists.");

        var category = new Category
        {
            Name = dto.Name.Trim(),
            Color = dto.Color
        };

        var created = await _categoryRepository.CreateAsync(category, cancellationToken);
        return MapToDto(created);
    }

    private static CategoryDto MapToDto(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Color = category.Color,
        TaskCount = category.Tasks.Count(t => !t.IsDeleted),
        CreatedAt = category.CreatedAt
    };
}
