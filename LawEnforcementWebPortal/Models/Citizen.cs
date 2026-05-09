using System.ComponentModel.DataAnnotations;

namespace LawEnforcementWebPortal.Models;

public class Citizen
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [StringLength(255, ErrorMessage = "Email cannot exceed 255 characters")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required")]
    [StringLength(15, MinimumLength = 10, ErrorMessage = "Phone number must be between 10 and 15 characters")]
    [RegularExpression(@"^[0-9+()\s-]*$", ErrorMessage = "Phone number contains invalid characters")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password hash is required")]
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
}
