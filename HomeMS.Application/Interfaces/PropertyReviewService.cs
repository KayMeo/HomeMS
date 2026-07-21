using Microsoft.EntityFrameworkCore;
using HomeMS.Application.Interfaces;
using HomeMS.Domain.Entities;

namespace HomeMS.Application.Services
{
    public interface IPropertyReviewService
    {
        // Changed Guid propertyId to int propertyId
        Task<PropertyReview> SubmitReviewAsync(Guid tenantId, int propertyId, int rating, string comment);
        Task<List<PropertyReview>> GetPropertyReviewsAsync(int propertyId);
    }

    public class PropertyReviewService : IPropertyReviewService
    {
        private readonly IAppDbContext _context;

        public PropertyReviewService(IAppDbContext context)
        {
            _context = context;
        }

        // Changed Guid propertyId to int propertyId
        public async Task<PropertyReview> SubmitReviewAsync(Guid tenantId, int propertyId, int rating, string comment)
        {
            if (rating < 1 || rating > 5)
                throw new ArgumentException("Rating metrics must scale strictly between 1 and 5 stars.");

            // Both sides are now 'int' so the comparison compiles perfectly!
            var activeLease = await _context.Leases
                .Include(l => l.Room)
                .FirstOrDefaultAsync(l => 
                    l.TenantId == tenantId && 
                    (l.PropertyId == propertyId || (l.Room != null && l.Room.PropertyId == propertyId))
                );

            if (activeLease == null)
                throw new UnauthorizedAccessException("Verification Failed: You can only review properties where you have an active or historical lease agreement.");

            bool alreadyReviewed = await _context.PropertyReviews.AnyAsync(r => 
                r.TenantId == tenantId && r.PropertyId == propertyId
            );

            if (alreadyReviewed)
                throw new InvalidOperationException("Profile verification indicates you have already submitted feedback.");

            var review = new PropertyReview
            {
                TenantId = tenantId,
                PropertyId = propertyId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.UtcNow,
                RoomNumber = activeLease.Room?.RoomNumber 
            };

            _context.PropertyReviews.Add(review);
            await _context.SaveChangesAsync();

            return review;
        }

        // Changed Guid propertyId to int propertyId
        public async Task<List<PropertyReview>> GetPropertyReviewsAsync(int propertyId)
        {
            return await _context.PropertyReviews
                .Where(r => r.PropertyId == propertyId)
                .Include(r => r.Tenant)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}