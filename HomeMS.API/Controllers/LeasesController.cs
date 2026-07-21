using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HomeMS.Infrastructure.Data;
using HomeMS.Domain.Entities;

namespace HomeMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeasesController : ControllerBase
{
    private readonly AppDbContext _context;
    public LeasesController(AppDbContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> CreateLease([FromBody] Lease lease)
    {
        // 1. Enforce your core Polymorphic Validation Constraint 
        if ((lease.PropertyId.HasValue && lease.RoomId.HasValue) || 
            (!lease.PropertyId.HasValue && !lease.RoomId.HasValue))
        {
            return BadRequest("A valid lease contract must map to exactly one Property or one Room, never both or neither.");
        }

        // 2. Cascade Status Transitions: If a room lease is signed, switch state to Occupied 
        if (lease.RoomId.HasValue)
        {
            var room = await _context.Rooms.FindAsync(lease.RoomId.Value);
            if (room == null) return BadRequest("Target room does not exist.");
            if (room.Status == "Occupied") return BadRequest("This room is already occupied under another active contract.");
            
            room.Status = "Occupied";
        }

        _context.Leases.Add(lease);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetLeaseById), new { id = lease.Id }, lease);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLeaseById(Guid id)
    {
        var lease = await _context.Leases
            .Include(l => l.Occupants)
            .FirstOrDefaultAsync(l => l.Id == id);
            
        return lease == null ? NotFound() : Ok(lease);
    }
}