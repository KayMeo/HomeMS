namespace HomeMS.Domain.Entities;

public class InvoiceLineItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty; 
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty; 
    
    public decimal? MeterBefore { get; set; }  
    public decimal? MeterAfter { get; set; }   

    public Guid InvoiceId { get; set; }
    public Invoice Invoice { get; set; } = null!;
}