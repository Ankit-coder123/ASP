using System.ComponentModel.DataAnnotations;

namespace AspNetRazorPagesBasics.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2 to 50 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Enter a valid email address")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course is required")]
    public string Course { get; set; } = string.Empty;

    [Range(16, 60, ErrorMessage = "Age must be between 16 and 60")]
    public int Age { get; set; } = 18;
}
