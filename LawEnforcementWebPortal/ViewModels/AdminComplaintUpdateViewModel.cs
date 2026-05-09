using System.ComponentModel.DataAnnotations;
using LawEnforcementWebPortal.Models;

namespace LawEnforcementWebPortal.ViewModels;

public class AdminComplaintUpdateViewModel
{
    public int Id { get; set; }

    public string ComplaintNumber { get; set; } = string.Empty;

    public string CitizenName { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string IncidentLocation { get; set; } = string.Empty;

    public DateTime IncidentDate { get; set; }

    [Required]
    public ComplaintStatus Status { get; set; }

    [Display(Name = "Admin Remarks")]
    [StringLength(500)]
    public string? AdminRemarks { get; set; }
}
