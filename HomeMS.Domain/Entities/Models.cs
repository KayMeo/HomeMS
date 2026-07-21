namespace HomeMS.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Cccd { get; set; } = string.Empty; 
    public string Phone { get; set; } = string.Empty;
    public DateTime Dob { get; set; }

    public ICollection<Property> OwnedProperties { get; set; } = new List<Property>();
    public ICollection<Lease> Tenancies { get; set; } = new List<Lease>();
}

public class Property
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    // BỎ BasePrice khỏi đây
    public string Status { get; set; } = "Active"; // Active / Inactive / UnderMaintenance
                                                     // KHÔNG phải "Available" kiểu rental status nữa

    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public Guid? ManagerId { get; set; }
    public User? Manager { get; set; }

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
    public ICollection<Lease> Leases { get; set; } = new List<Lease>();
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
    public ICollection<PropertyReview> Reviews { get; set; } = new List<PropertyReview>();
}

public class Room
{
    public int Id { get; set; }
    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public string RoomNumber { get; set; } = string.Empty;
    // BỎ BasePrice khỏi đây luôn
    public string Status { get; set; } = "Active"; // trạng thái vật lý phòng, không phải trạng thái thuê

    public ICollection<Lease> Leases { get; set; } = new List<Lease>();
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}

public class Listing
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public int? PropertyId { get; set; }
    public Property? Property { get; set; }

    public int? RoomId { get; set; }
    public Room? Room { get; set; }

    public decimal Price { get; set; } // giá thuê CHỈ tồn tại ở đây
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "Active"; // Active, Suspended, Rented
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Lease
{
    public Guid Id { get; set; }
    
    public Guid TenantId { get; set; }
    public User Tenant { get; set; } = null!;

    public int? PropertyId { get; set; } 
    public Property? Property { get; set; }

    public int? RoomId { get; set; } 
    public Room? Room { get; set; }

    public decimal RentPrice { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = "Active";

    public ICollection<Occupant> Occupants { get; set; } = new List<Occupant>();
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();

    public bool IsValidPolymorphicTarget()
    {
        return (PropertyId.HasValue && !RoomId.HasValue) || (!PropertyId.HasValue && RoomId.HasValue);
    }
}

public class Occupant
{
    public Guid Id { get; set; }
    public Guid LeaseId { get; set; }
    public Lease Lease { get; set; } = null!;

    public string Name { get; set; } = string.Empty;
    public string Cccd { get; set; } = string.Empty; // Indexed for legal audits
    public string Phone { get; set; } = string.Empty;
    public DateTime Dob { get; set; }
    public bool IsMainRenter { get; set; } // True if this occupant is the financial lease signer
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

public class Complaint
{
    public int Id { get; set; }
    
    public Guid TenantId { get; set; }
    public User Tenant { get; set; } = null!;

    public int PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public Guid? AssignedManagerId { get; set; }
    public User? AssignedManager { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, InProgress, Resolvedx   
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}