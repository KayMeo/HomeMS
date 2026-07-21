using Microsoft.EntityFrameworkCore;
using HomeMS.Domain.Entities;
using HomeMS.Application.Interfaces;

namespace HomeMS.Infrastructure.Data;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {}

    // Registering your high-grade tables
    public DbSet<User> Users { get; set; }
    public DbSet<Property> Properties { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Listing> Listings { get; set; }
    public DbSet<Lease> Leases { get; set; }
    public DbSet<Occupant> Occupants { get; set; }
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceLineItem> InvoiceLineItems => Set<InvoiceLineItem>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Complaint> Complaints => Set<Complaint>();
    public DbSet<PropertyReview> PropertyReviews => Set<PropertyReview>();
    public DbSet<Device> Devices => Set<Device>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==========================================
        // 1. USER CONSTRAINTS & HIGH-SCALE INDEXES
        // ==========================================
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            
            // Industrial Scaling: B-Tree Indexes for lightning-fast lookups
            entity.HasIndex(u => u.Email).IsUnique(); 
            entity.HasIndex(u => u.Cccd).IsUnique();   
        });

        // ==========================================
        // 2. PROPERTY RELATIONSHIPS (WHOLE HOUSE)
        // ==========================================
        modelBuilder.Entity<Property>(entity =>
        {
            entity.HasKey(p => p.Id);
            
            entity.HasOne(p => p.Owner)
                  .WithMany(u => u.OwnedProperties)
                  .HasForeignKey(p => p.OwnerId)
                  .OnDelete(DeleteBehavior.Cascade);
            
            entity.HasOne(p => p.Manager)
                  .WithMany() // Managers don't need a collection on User entity unless you want it
                  .HasForeignKey(p => p.ManagerId)
                  .OnDelete(DeleteBehavior.Restrict); // Protects property data integrity
        });

        // ==========================================
        // 3. ROOM RELATIONSHIPS (SUB-UNITS)
        // ==========================================
        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasKey(r => r.Id);
            
            entity.HasOne(r => r.Property)
                  .WithMany(p => p.Rooms)
                  .HasForeignKey(r => r.PropertyId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Listing>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Price)
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(e => e.Title)
                      .HasMaxLength(255)
                      .IsRequired();

                // Relation A: Links optionally to a full Property layout
                entity.HasOne(l => l.Property)
                      .WithMany(p => p.Listings)
                      .HasForeignKey(l => l.PropertyId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Relation B: Links optionally to a single specific Room sub-unit
                entity.HasOne(l => l.Room)
                      .WithMany(r => r.Listings)
                      .HasForeignKey(l => l.RoomId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

        // ==========================================
        // 4. LEASE RELATIONSHIPS (POLYMORPHIC CONTRACT BRIDGE)
        // ==========================================
        modelBuilder.Entity<Lease>(entity =>
        {
            entity.HasKey(l => l.Id);

            // Financial Guarantor (The Renter signing the bill)
            entity.HasOne(l => l.Tenant)
                  .WithMany(u => u.Tenancies)
                  .HasForeignKey(l => l.TenantId)
                  .OnDelete(DeleteBehavior.Restrict); // Keep lease records even if user profiles shift

            // OPTION A: Links to whole house (Nullable)
            entity.HasOne(l => l.Property)
                  .WithMany(p => p.Leases)
                  .HasForeignKey(l => l.PropertyId)
                  .OnDelete(DeleteBehavior.SetNull);

            // OPTION B: Links to single room (Nullable)
            entity.HasOne(l => l.Room)
                  .WithMany(r => r.Leases)
                  .HasForeignKey(l => l.RoomId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

		modelBuilder.Entity<ChatMessage>(entity =>
		{
			entity.HasKey(cm => cm.Id);

                  entity.Property(cm => cm.MessageText)
                        .HasMaxLength(2000)
                        .IsRequired();

			entity.HasOne(cm => cm.Sender)
				.WithMany()
				.HasForeignKey(cm => cm.SenderId)
				.OnDelete(DeleteBehavior.Restrict);

			entity.HasOne(cm => cm.Receiver)
				.WithMany()
				.HasForeignKey(cm => cm.ReceiverId)
				.OnDelete(DeleteBehavior.Restrict);
		});

        // ==========================================
        // 5. OCCUPANT RELATIONSHIPS (LEGAL REGISTRATION COMPLIANCE)
        // ==========================================
        modelBuilder.Entity<Occupant>(entity =>
        {
            entity.HasKey(o => o.Id);
            
            // Fast scanning index for unexpected police/administrative checks (Tạm trú)
            entity.HasIndex(o => o.Cccd);

            entity.HasOne(o => o.Lease)
                  .WithMany(l => l.Occupants)
                  .HasForeignKey(o => o.LeaseId)
                  .OnDelete(DeleteBehavior.Cascade); // Wiping a lease clears out its current occupants list
        });

        // ==========================================
        // 6. COMPLAINT RELATIONSHIPS
        // ==========================================
        modelBuilder.Entity<Complaint>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.HasOne(c => c.Property)
                  .WithMany()
                  .HasForeignKey(c => c.PropertyId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.Tenant)
                  .WithMany()
                  .HasForeignKey(c => c.TenantId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.AssignedManager)
                  .WithMany()
                  .HasForeignKey(c => c.AssignedManagerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

		modelBuilder.Entity<PropertyReview>(entity =>
		{
			// Key configuration (EF Core automatically knows 'int' is an Identity/Serial column)
                entity.HasKey(r => r.Id); 

                entity.Property(r => r.Comment)
                      .HasMaxLength(1000)
                      .IsRequired();

                entity.Property(r => r.Rating)
                      .IsRequired();

                // Database constraint validation rule
                entity.ToTable(t => t.HasCheckConstraint("CK_PropertyReview_Rating", "\"Rating\" >= 1 AND \"Rating\" <= 5"));

                // Relationship: User/Tenant (Guid) -> Reviews (Many)
                entity.HasOne(r => r.Tenant)
                      .WithMany()
                      .HasForeignKey(r => r.TenantId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relationship: Property (int) -> Reviews (Many)
                entity.HasOne(r => r.Property)
                      .WithMany(p => p.Reviews)
                      .HasForeignKey(r => r.PropertyId)
                      .OnDelete(DeleteBehavior.Cascade);
		});

		// --- INVOICE CONFIGURATION ---
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(i => i.Id);

                entity.Property(i => i.InvoiceNumber)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(i => i.Status)
                      .HasMaxLength(50)
                      .IsRequired();

                // Dynamic Property Rule: Tell EF Core to ignore TotalAmount in DB columns
                entity.Ignore(i => i.TotalAmount);

                // Parent Relation: Lease (1) -> Invoices (Many)
                entity.HasOne(i => i.Lease)
                      .WithMany(l => l.Invoices) 
                      .HasForeignKey(i => i.LeaseId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // --- INVOICE LINE ITEM CONFIGURATION ---
            modelBuilder.Entity<InvoiceLineItem>(entity =>
            {
                entity.HasKey(li => li.Id);

                entity.Property(li => li.Title)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(li => li.Amount)
                      .HasColumnType("decimal(18,2)")
                      .IsRequired();

                entity.Property(li => li.MeterBefore)
                      .HasColumnType("decimal(18,2)");

                entity.Property(li => li.MeterAfter)
                      .HasColumnType("decimal(18,2)");

                // Child Relation: Invoice (1) -> LineItems (Many)
                entity.HasOne(li => li.Invoice)
                      .WithMany(i => i.LineItems)
                      .HasForeignKey(li => li.InvoiceId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

        // ==========================================
        // 7. ESP32 DEVICE HARDWARE CONFIGURATION
        // ==========================================
        modelBuilder.Entity<Device>(entity =>
        {
            // Using your string Id field as the Primary Key
            entity.HasKey(d => d.Id);
            
            entity.Property(d => d.Name)
                  .HasDefaultValue("ESP32-Sensor-Node");

            entity.Property(d => d.Status)
                  .HasDefaultValue("Offline");

            // Required 1-to-Many link: Device belongs strictly to one Room
            entity.HasOne(d => d.Room)
                  .WithMany() // Can add an ICollection<Device> to Room model later if you want
                  .HasForeignKey(d => d.RoomId)
                  .OnDelete(DeleteBehavior.Cascade); // Wiping a room cleans up its hardware records
        });

    }
}