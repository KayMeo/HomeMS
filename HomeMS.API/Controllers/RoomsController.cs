using Microsoft.AspNetCore.Mvc;
using HomeMS.Infrastructure.Data;
using HomeMS.Domain.Entities;

namespace HomeMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _context;
    public RoomsController(AppDbContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> CreateRoom([FromBody] Room room)
    {
        // Set default state explicitly
        room.Status = "Active";
        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetRoomById), new { id = room.Id }, room);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetRoomById(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        return room == null ? NotFound() : Ok(room);
    }
    
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string newStatus)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return NotFound();
        
        room.Status = newStatus; // Active / Maintenance / Inactive 
        await _context.SaveChangesAsync();
        return NoContent();
    }
}