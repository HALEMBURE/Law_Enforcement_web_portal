using LawEnforcementWebPortal.Data;
using LawEnforcementWebPortal.Models;
using LawEnforcementWebPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LawEnforcementWebPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ComplaintsApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILoggingService _logger;

    public ComplaintsApiController(ApplicationDbContext context, ILoggingService logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<object>> GetComplaint(int id)
    {
        try
        {
            var complaint = await _context.Complaints
                .Include(c => c.Citizen)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (complaint == null)
            {
                _logger.LogWarning("Complaint with ID {ComplaintId} not found", id);
                return NotFound(new { message = "Complaint not found" });
            }

            if (!CanAccessComplaint(complaint))
            {
                return Forbid();
            }

            if (User.IsInRole(UserRoles.Admin))
            {
                return Ok(new
                {
                    complaint.Id,
                    complaint.ComplaintNumber,
                    complaint.Subject,
                    complaint.Description,
                    complaint.IncidentLocation,
                    complaint.IncidentDate,
                    complaint.SubmittedAt,
                    Status = complaint.Status.ToString(),
                    complaint.AdminRemarks,
                    Citizen = new
                    {
                        complaint.Citizen?.Id,
                        complaint.Citizen?.FullName,
                        complaint.Citizen?.Email
                    }
                });
            }

            return Ok(new
            {
                complaint.Id,
                complaint.ComplaintNumber,
                complaint.Subject,
                complaint.Description,
                complaint.IncidentLocation,
                complaint.IncidentDate,
                complaint.SubmittedAt,
                Status = complaint.Status.ToString(),
                complaint.AdminRemarks
            });
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving complaint {ComplaintId}", ex, id);
            return StatusCode(500, new { message = "Error retrieving complaint" });
        }
    }

    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<object>> GetComplaints([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var query = _context.Complaints.Include(c => c.Citizen);

            var totalCount = await query.CountAsync();
            var complaints = await query
                .OrderByDescending(c => c.SubmittedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return Ok(new
            {
                total = totalCount,
                page,
                pageSize,
                complaints = complaints.Select(c => new
                {
                    c.Id,
                    c.ComplaintNumber,
                    c.Subject,
                    c.IncidentDate,
                    c.SubmittedAt,
                    Status = c.Status.ToString()
                })
            });
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving complaints", ex);
            return StatusCode(500, new { message = "Error retrieving complaints" });
        }
    }

    [HttpPost("{complaintId}/remarks")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<object>> AddAdminRemarks(int complaintId, [FromBody] AdminRemarksRequest request)
    {
        try
        {
            var complaint = await _context.Complaints.FindAsync(complaintId);
            if (complaint == null)
                return NotFound(new { message = "Complaint not found" });

            complaint.AdminRemarks = request.Remarks;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Admin remarks added to complaint {ComplaintId}", complaintId);
            return Ok(new { message = "Remarks updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError("Error adding admin remarks to complaint {ComplaintId}", ex, complaintId);
            return StatusCode(500, new { message = "Error updating remarks" });
        }
    }

    [HttpPut("{complaintId}/status")]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = "AdminOnly")]
    public async Task<ActionResult<object>> UpdateComplaintStatus(int complaintId, [FromBody] StatusUpdateRequest request)
    {
        try
        {
            var complaint = await _context.Complaints.FindAsync(complaintId);
            if (complaint == null)
                return NotFound(new { message = "Complaint not found" });

            if (!Enum.TryParse(request.Status, out ComplaintStatus status))
                return BadRequest(new { message = "Invalid status value" });

            complaint.Status = status;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Complaint {ComplaintId} status updated to {Status}", complaintId, status);
            return Ok(new { message = "Status updated successfully", status = status.ToString() });
        }
        catch (Exception ex)
        {
            _logger.LogError("Error updating complaint status {ComplaintId}", ex, complaintId);
            return StatusCode(500, new { message = "Error updating status" });
        }
    }

    private bool CanAccessComplaint(Complaint complaint)
    {
        if (User.IsInRole(UserRoles.Admin))
        {
            return true;
        }

        if (!User.IsInRole(UserRoles.Citizen))
        {
            return false;
        }

        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(currentUserId, out var citizenId) && citizenId == complaint.CitizenId;
    }
}

public class AdminRemarksRequest
{
    public string Remarks { get; set; } = string.Empty;
}

public class StatusUpdateRequest
{
    public string Status { get; set; } = string.Empty;
}
