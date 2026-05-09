using System.ComponentModel.DataAnnotations;

namespace LawEnforcementWebPortal.ViewModels;

public class ComplaintCreateViewModel
{
    [Required]
    [StringLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Incident Location")]
    public string IncidentLocation { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Incident Date")]
    public DateTime IncidentDate { get; set; } = DateTime.Today;
}
