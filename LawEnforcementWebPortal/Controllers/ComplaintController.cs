using System.Security.Claims;
using LawEnforcementWebPortal.Data;
using LawEnforcementWebPortal.Models;
using LawEnforcementWebPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LawEnforcementWebPortal.Controllers;

[Authorize(Policy = "CitizenOnly")]
public class ComplaintController : Controller
{
    private readonly ApplicationDbContext _context;

    public ComplaintController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ComplaintCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ComplaintCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var citizenId = GetCurrentCitizenId();

        var complaint = new Complaint
        {
            ComplaintNumber = GenerateComplaintNumber(),
            Subject = model.Subject,
            Description = model.Description,
            IncidentLocation = model.IncidentLocation,
            IncidentDate = model.IncidentDate,
            SubmittedAt = DateTime.Now,
            Status = ComplaintStatus.Submitted,
            CitizenId = citizenId
        };

        _context.Complaints.Add(complaint);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Complaint submitted successfully. Your complaint number is {complaint.ComplaintNumber}.";
        return RedirectToAction(nameof(Track));
    }

    [HttpGet]
    public async Task<IActionResult> Track()
    {
        var citizenId = GetCurrentCitizenId();
        var complaints = await _context.Complaints
            .Where(c => c.CitizenId == citizenId)
            .OrderByDescending(c => c.SubmittedAt)
            .ToListAsync();

        return View(complaints);
    }

    private int GetCurrentCitizenId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    private static string GenerateComplaintNumber()
    {
        return $"FIR-{DateTime.Now:yyyyMMddHHmmssfff}-{Guid.NewGuid().ToString()[..4].ToUpper()}";
    }
}
