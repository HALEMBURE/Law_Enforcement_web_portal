using LawEnforcementWebPortal.Data;
using LawEnforcementWebPortal.Models;
using LawEnforcementWebPortal.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LawEnforcementWebPortal.Controllers;

[Authorize(Policy = "AdminOnly")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var complaints = await _context.Complaints
            .Include(c => c.Citizen)
            .OrderByDescending(c => c.SubmittedAt)
            .ToListAsync();

        return View(complaints);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var complaint = await _context.Complaints
            .Include(c => c.Citizen)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (complaint is null)
        {
            return NotFound();
        }

        var model = new AdminComplaintUpdateViewModel
        {
            Id = complaint.Id,
            ComplaintNumber = complaint.ComplaintNumber,
            CitizenName = complaint.Citizen?.FullName ?? string.Empty,
            Subject = complaint.Subject,
            Description = complaint.Description,
            IncidentLocation = complaint.IncidentLocation,
            IncidentDate = complaint.IncidentDate,
            Status = complaint.Status,
            AdminRemarks = complaint.AdminRemarks
        };

        ViewBag.StatusList = GetStatusList();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminComplaintUpdateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.StatusList = GetStatusList();
            return View(model);
        }

        var complaint = await _context.Complaints.FirstOrDefaultAsync(c => c.Id == model.Id);
        if (complaint is null)
        {
            return NotFound();
        }

        complaint.Status = model.Status;
        complaint.AdminRemarks = model.AdminRemarks;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Dashboard));
    }

    private static IEnumerable<SelectListItem> GetStatusList()
    {
        return Enum.GetValues<ComplaintStatus>()
            .Select(status => new SelectListItem
            {
                Text = status.ToString(),
                Value = status.ToString()
            });
    }
}
