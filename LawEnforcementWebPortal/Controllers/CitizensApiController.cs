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
public class CitizensApiController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILoggingService _logger;

    public CitizensApiController(ApplicationDbContext context, ILoggingService logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet("{id}/complaints")]
    [Authorize(Policy = "CitizenOnly")]
    public async Task<ActionResult<object>> GetCitizenComplaints(int id, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            if (!CanAccessCitizen(id))
            {
                return Forbid();
            }

            var query = _context.Complaints.Where(c => c.CitizenId == id);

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
            _logger.LogError("Error retrieving citizen complaints for citizen {CitizenId}", ex, id);
            return StatusCode(500, new { message = "Error retrieving complaints" });
        }
    }

    [HttpGet("{id}")]
    [Authorize(Policy = "CitizenOnly")]
    public async Task<ActionResult<object>> GetCitizen(int id)
    {
        try
        {
            if (!CanAccessCitizen(id))
            {
                return Forbid();
            }

            var citizen = await _context.Citizens
                .Include(c => c.Complaints)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (citizen == null)
            {
                _logger.LogWarning("Citizen with ID {CitizenId} not found", id);
                return NotFound(new { message = "Citizen not found" });
            }

            return Ok(new
            {
                citizen.Id,
                citizen.FullName,
                citizen.Email,
                citizen.PhoneNumber,
                ComplaintCount = citizen.Complaints?.Count ?? 0
            });
        }
        catch (Exception ex)
        {
            _logger.LogError("Error retrieving citizen {CitizenId}", ex, id);
            return StatusCode(500, new { message = "Error retrieving citizen" });
        }
    }

    private bool CanAccessCitizen(int citizenId)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(currentUserId, out var currentCitizenId) && currentCitizenId == citizenId;
    }
}
