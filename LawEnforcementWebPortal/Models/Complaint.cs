using System.ComponentModel.DataAnnotations;

namespace LawEnforcementWebPortal.Models;

public class Complaint
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Complaint number is required")]
    [StringLength(20, MinimumLength = 5, ErrorMessage = "Complaint number must be between 5 and 20 characters")]
    [RegularExpression(@"^[A-Z0-9-]*$", ErrorMessage = "Complaint number can only contain uppercase letters, numbers, and hyphens")]
    public string ComplaintNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Subject is required")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "Subject must be between 5 and 150 characters")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(1000, MinimumLength = 20, ErrorMessage = "Description must be between 20 and 1000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Incident location is required")]
    [StringLength(200, MinimumLength = 5, ErrorMessage = "Location must be between 5 and 200 characters")]
    public string IncidentLocation { get; set; } = string.Empty;

    [Required(ErrorMessage = "Incident date is required")]
    [DataType(DataType.Date, ErrorMessage = "Invalid date format")]
    public DateTime IncidentDate { get; set; }

    [Required(ErrorMessage = "Submitted date is required")]
    public DateTime SubmittedAt { get; set; }

    [Range(1, 5, ErrorMessage = "Invalid complaint status")]
    public ComplaintStatus Status { get; set; }

    [StringLength(500, ErrorMessage = "Admin remarks cannot exceed 500 characters")]
    public string? AdminRemarks { get; set; }

    [Required(ErrorMessage = "Citizen ID is required")]
    public int CitizenId { get; set; }
    public Citizen? Citizen { get; set; }
}
