using Microsoft.EntityFrameworkCore;
using HomeMS.Domain.Entities;

namespace HomeMS.Application.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<User> Users { get; }
        DbSet<Property> Properties { get; }
        DbSet<Room> Rooms { get; }
        DbSet<Lease> Leases { get; }
        DbSet<Listing> Listings { get; }
        DbSet<Invoice> Invoices { get; }
        DbSet<InvoiceLineItem> InvoiceLineItems { get; }
        DbSet<PropertyReview> PropertyReviews { get; }
        DbSet<ChatMessage> ChatMessages { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}