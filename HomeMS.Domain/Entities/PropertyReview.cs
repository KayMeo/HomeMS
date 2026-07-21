namespace HomeMS.Domain.Entities;

public class PropertyReview
{
    public int Id { get; set; } // PK

    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public Guid TenantId { get; set; }
    public User Tenant { get; set; } = null!;

    public string? RoomNumber { get; set; } 

    // Rating value (e.g., 1 to 5 stars)
    public int Rating { get; set; } 
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}