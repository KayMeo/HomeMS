using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HomeMS.Infrastructure.Data;
using HomeMS.Domain.Entities;

namespace HomeMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComplaintsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ComplaintsController(AppDbContext context)
    {
        _context = context;
    }

    // 1. SUBMIT COMPLAINT (Tenant Actions)
    [HttpPost]
    public async Task<IActionResult> SubmitComplaint([FromBody] Complaint complaint)
    {
        // Find the property to identify who manages it
        var property = await _context.Properties.FindAsync(complaint.PropertyId);
        if (property == null) return NotFound("The specified property does not exist.");

        // Smart Routing: If a building manager exists, assign it to them. Otherwise, default to the owner.
        complaint.AssignedManagerId = property.ManagerId.HasValue ? property.ManagerId.Value : property.OwnerId;
        complaint.Status = "Pending";
        complaint.CreatedAt = DateTime.UtcNow;

        _context.Complaints.Add(complaint);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetComplaintById), new { id = complaint.Id }, complaint);
    }

    // 2. GET COMPLAINTS ASSIGNED TO A MANAGER / OWNER
    [HttpGet("assigned/{managerId}")]
    public async Task<IActionResult> GetManagerComplaints(Guid managerId)
    {
        var tickets = await _context.Complaints
            .Where(c => c.AssignedManagerId == managerId)
            .Include(c => c.Tenant)
            .Include(c => c.Property)
            .ToListAsync();

        return Ok(tickets);
    }

    // 3. UPDATE TICKET STATUS (Manager Actions: Pending -> InProgress -> Resolved)
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateTicketStatus(int id, [FromBody] string newStatus)
    {
        var complaint = await _context.Complaints.FindAsync(id);
        if (complaint == null) return NotFound();

        complaint.Status = newStatus;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetComplaintById(int id)
    {
        var complaint = await _context.Complaints.FindAsync(id);
        return complaint == null ? NotFound() : Ok(complaint);
    }
}