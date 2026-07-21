using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HomeMS.Application.Interfaces;
using HomeMS.Domain.Entities;

namespace HomeMS.Application.Services
{
    public interface IInvoiceService
    {
        Task<Invoice> GenerateMonthlyRentInvoiceAsync(Guid leaseId);
        Task<InvoiceLineItem> AddUtilityLineItemAsync(Guid invoiceId, string utilityType, decimal currentMeterReading, decimal ratePerUnit);
    }

    public class InvoiceService : IInvoiceService
    {
        private readonly IAppDbContext _context; // <-- Injected Interface

        public InvoiceService(IAppDbContext context)
        {
            _context = context;
        }

        public async Task<Invoice> GenerateMonthlyRentInvoiceAsync(Guid leaseId)
        {
            var lease = await _context.Leases
                .Include(l => l.Property)
                .Include(l => l.Room)
                .FirstOrDefaultAsync(l => l.Id == leaseId);

            if (lease == null)
                throw new ArgumentException("Active lease agreement not found.");

            string invoiceNum = $"INV-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";

            var invoice = new Invoice
            {
                Id = Guid.NewGuid(),
                LeaseId = leaseId,
                InvoiceNumber = invoiceNum,
                CreatedAt = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(10),
                Status = "Unpaid"
            };

            var baseRentLine = new InvoiceLineItem
            {
                Id = Guid.NewGuid(),
                InvoiceId = invoice.Id,
                Title = "Base Rent Charge",
                Amount = lease.RentPrice,
                Description = $"Monthly contract rent for asset: {(lease.Property?.Name ?? $"Room #{lease.Room?.RoomNumber}")}"
            };

            invoice.LineItems.Add(baseRentLine);

            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();

            return invoice;
        }

        public async Task<InvoiceLineItem> AddUtilityLineItemAsync(Guid invoiceId, string utilityType, decimal currentMeterReading, decimal ratePerUnit)
        {
            var invoice = await _context.Invoices
                .Include(i => i.LineItems)
                .FirstOrDefaultAsync(i => i.Id == invoiceId);

            if (invoice == null)
                throw new ArgumentException("Invoice targeting error.");
                
            if (invoice.Status == "Paid")
                throw new InvalidOperationException("Cannot add charges to an already settled invoice.");

            var lastReading = await _context.InvoiceLineItems
                .Where(li => li.Title.Contains(utilityType) && li.MeterAfter.HasValue)
                .OrderByDescending(li => li.Invoice.CreatedAt)
                .Select(li => li.MeterAfter)
                .FirstOrDefaultAsync() ?? 0;

            decimal consumption = currentMeterReading - lastReading;
            if (consumption < 0) consumption = 0;

            decimal calculatedCost = consumption * ratePerUnit;

            var utilityLine = new InvoiceLineItem
            {
                Id = Guid.NewGuid(),
                InvoiceId = invoiceId,
                Title = $"Smart {utilityType} Utility Fee",
                Description = $"Consumed: {consumption} units (Reading: {lastReading} -> {currentMeterReading} @ ${ratePerUnit}/unit)",
                MeterBefore = lastReading,
                MeterAfter = currentMeterReading,
                Amount = calculatedCost
            };

            _context.InvoiceLineItems.Add(utilityLine);
            await _context.SaveChangesAsync();

            return utilityLine;
        }
    }
}