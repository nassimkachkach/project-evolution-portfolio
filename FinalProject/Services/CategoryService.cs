using FinalProject.Dtos;
using FinalProject.Entities;
using FinalProject.Exceptions;
using FinalProject.Repositories;

namespace FinalProject.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetMyCategoriesAsync();
    Task<CategoryDto> GetByIdAsync(int id);
    Task<CategoryDto> CreateAsync(SaveCategoryDto dto);
    Task<CategoryDto> UpdateAsync(int id, SaveCategoryDto dto);
    Task DeleteAsync(int id);
}

// Business rules for categories:
// - a category belongs to the user who created it (ownership, 403 for others);
// - names are unique per user (409 Conflict);
// - deleting a category keeps its tasks, they just get "no category".
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    private readonly ICurrentUserService _currentUser;

    public CategoryService(ICategoryRepository categories, ICurrentUserService currentUser)
    {
        _categories = categories;
        _currentUser = currentUser;
    }

    public Task<List<CategoryDto>> GetMyCategoriesAsync()
    {
        return _categories.GetForUserAsync(_currentUser.UserId);
    }

    public async Task<CategoryDto> GetByIdAsync(int id)
    {
        Category category = await GetOwnedCategoryAsync(id);
        return await ToDtoAsync(category);
    }

    public async Task<CategoryDto> CreateAsync(SaveCategoryDto dto)
    {
        string name = await ValidateNameAsync(dto.Name, null);

        Category category = new Category
        {
            Name = name,
            UserId = _currentUser.UserId
        };

        await _categories.AddAsync(category);
        return new CategoryDto { Id = category.Id, Name = category.Name };
    }

    public async Task<CategoryDto> UpdateAsync(int id, SaveCategoryDto dto)
    {
        Category category = await GetOwnedCategoryAsync(id);
        category.Name = await ValidateNameAsync(dto.Name, id);

        await _categories.UpdateAsync(category);
        return await ToDtoAsync(category);
    }

    public async Task DeleteAsync(int id)
    {
        Category category = await GetOwnedCategoryAsync(id);
        await _categories.DeleteAsync(category);
    }

    // ---------- helpers ----------

    private async Task<Category> GetOwnedCategoryAsync(int id)
    {
        Category? category = await _categories.GetByIdAsync(id);

        if (category == null)
        {
            throw new NotFoundException($"Category {id} was not found.");
        }

        if (category.UserId != _currentUser.UserId)
        {
            throw new ForbiddenException("You can not access a category of another user.");
        }

        return category;
    }

    private async Task<string> ValidateNameAsync(string name, int? currentCategoryId)
    {
        name = name.Trim();
        if (name.Length < 2)
        {
            throw new ValidationException("Name", "Name must have at least 2 characters (spaces do not count).");
        }

        if (await _categories.NameExistsAsync(_currentUser.UserId, name, currentCategoryId))
        {
            throw new ConflictException($"You already have a category called '{name}'.");
        }

        return name;
    }

    private async Task<CategoryDto> ToDtoAsync(Category category)
    {
        (int total, int open) = await _categories.CountTasksAsync(category.Id);
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            TaskCount = total,
            OpenTaskCount = open
        };
    }
}
