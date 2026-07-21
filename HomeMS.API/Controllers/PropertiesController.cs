using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HomeMS.Infrastructure.Data;
using HomeMS.Domain.Entities;

namespace HomeMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController : ControllerBase
{
    private readonly AppDbContext _context;
    public PropertiesController(AppDbContext context) => _context = context;

    [HttpPost]
    public async Task<IActionResult> CreateProperty([FromBody] Property property)
    {
        _context.Properties.Add(property);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPropertyById), new { id = property.Id }, property);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPropertyById(int id)
    {
        var property = await _context.Properties.Include(p => p.Rooms).FirstOrDefaultAsync(p => p.Id == id);
        return property == null ? NotFound() : Ok(property);
    }

    // GET: api/properties/search
    // Allows tenants to filter listings by location, price ranges, and type
    [HttpGet("search")]
    public async Task<IActionResult> SearchProperties(
        [FromQuery] string? location,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice)
    {
        var query = _context.Properties.AsQueryable();

        if (!string.IsNullOrWhiteSpace(location))
        {
            query = query.Where(p => p.Address.ToLower().Contains(location.ToLower())
                                || p.Name.ToLower().Contains(location.ToLower()));
        }

        var results = await query.Select(p => new
        {
            p.Id,
            p.Name,
            p.Address,
            // Listing đang active gắn trực tiếp vào property (thuê nguyên căn)
            PropertyListings = p.Listings.Where(l =>
                l.Status == "Active" &&
                (!minPrice.HasValue || l.Price >= minPrice.Value) &&
                (!maxPrice.HasValue || l.Price <= maxPrice.Value)
            ).ToList(),
            // Listing đang active gắn vào từng room (thuê theo phòng)
            RoomListings = p.Rooms.SelectMany(r => r.Listings.Where(l =>
                l.Status == "Active" &&
                (!minPrice.HasValue || l.Price >= minPrice.Value) &&
                (!maxPrice.HasValue || l.Price <= maxPrice.Value)
            )).ToList()
        })
        .Where(p => p.PropertyListings.Any() || p.RoomListings.Any())
        .ToListAsync();

        return Ok(results);
    }
}