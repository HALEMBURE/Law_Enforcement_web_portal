using System.ComponentModel.DataAnnotations;

namespace LawEnforcementWebPortal.Models;

public class Admin
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Admin name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password hash is required")]
    public string PasswordHash { get; set; } = string.Empty;
}
