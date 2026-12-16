using System.ComponentModel.DataAnnotations;

namespace FinalProject.Dtos;

// What the API returns for a category.
public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int TaskCount { get; set; }
    public int OpenTaskCount { get; set; }
}

// Body of POST /api/categories and PUT /api/categories/{id}
public class SaveCategoryDto
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = "";
}
