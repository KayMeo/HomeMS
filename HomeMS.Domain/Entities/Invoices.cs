namespace HomeMS.Domain.Entities;

public class Invoice
{
    public Guid Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty; 
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = "Unpaid"; 
    public DateTime? PaidAt { get; set; }

    public Guid LeaseId { get; set; }
    public Lease Lease { get; set; } = null!;

    public ICollection<InvoiceLineItem> LineItems { get; set; } = new List<InvoiceLineItem>();

    public decimal TotalAmount => LineItems.Sum(item => item.Amount);
}