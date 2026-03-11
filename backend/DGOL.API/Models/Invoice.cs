namespace DGOL.API.Models;

public class Invoice
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string? CustomerVatNumber { get; set; }
    public string? CustomerFiscalCode { get; set; }
    public string CustomerAddress { get; set; } = string.Empty;
    public decimal SubTotal { get; set; }
    public decimal VatRate { get; set; } = 22;
    public decimal VatAmount { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "Bozza"; // Bozza | Emessa | Pagata | Annullata
    public DateTime IssuedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<InvoiceLine> Lines { get; set; } = new();
}

public class InvoiceLine
{
    public int Id { get; set; }
    public int InvoiceId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
