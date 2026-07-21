using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HomeMS.Infrastructure.Data;
using HomeMS.Domain.Entities;

namespace HomeMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    private readonly AppDbContext _context;
    public ListingsController(AppDbContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> CreateListing([FromBody] Listing listing)
    {
        // Ràng buộc nghiệp vụ: đúng 1 trong 2 target, không cả hai không cả trống
        if ((listing.PropertyId == null) == (listing.RoomId == null))
            return BadRequest("Listing phải gắn với đúng một Property hoặc một Room.");

        // Optional nhưng nên có: chặn tạo listing trùng khi đã có listing Active cho cùng target
        var hasActive = listing.PropertyId != null
            ? await _context.Listings.AnyAsync(l => l.PropertyId == listing.PropertyId && l.Status == "Active")
            : await _context.Listings.AnyAsync(l => l.RoomId == listing.RoomId && l.Status == "Active");

        if (hasActive)
            return Conflict("Target này đã có một listing đang Active rồi.");

        listing.Status = "Active";
        listing.CreatedAt = DateTime.UtcNow;

        _context.Listings.Add(listing);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetListingById), new { id = listing.Id }, listing);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetListingById(Guid id)
    {
        var listing = await _context.Listings.FindAsync(id);
        return listing == null ? NotFound() : Ok(listing);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] string newStatus)
    {
        var listing = await _context.Listings.FindAsync(id);
        if (listing == null) return NotFound();

        listing.Status = newStatus; // Active, Suspended, Rented
        await _context.SaveChangesAsync();
        return NoContent();
    }
}