public class InvoiceResponseDto
{
    public string Id { get; set; } = string.Empty;

    public string CompanyId { get; set; } = string.Empty;

    public string InvoiceNumber { get; set; } = string.Empty;

    public string CustomerId { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public string BillingAddress { get; set; } = string.Empty;

    public string? CustomerGstNumber { get; set; }

    public string SellerName { get; set; } = string.Empty;

    public string SellerAddress { get; set; } = string.Empty;

    public string? SellerGstNumber { get; set; }

    public DateTime PurchaseDate { get; set; }

    public DateTime DueDate { get; set; }

    public string Currency { get; set; } = string.Empty;

    public List<InvoiceItemResponseDto> Items { get; set; }
        = new();

    public decimal SubTotal { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal OutstandingAmount { get; set; }

    public string PaymentStatus { get; set; } = string.Empty;

    public string InvoiceStatus { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public int Version { get; set; }
    public string? PublicLink { get; set; }
    public bool PublicLinkActive { get; set; }
}