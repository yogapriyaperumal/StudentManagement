using System.ComponentModel.DataAnnotations;

namespace StudentManagement.DTOs.Categories;

public class CategoryCreateDto
{
    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;
}