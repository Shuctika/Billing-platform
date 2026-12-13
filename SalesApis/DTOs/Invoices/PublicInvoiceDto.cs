public class PublicInvoiceDto
{
    public string InvoiceNumber { get; set; } = string.Empty;

    public string SellerName { get; set; } = string.Empty;

    public string SellerAddress { get; set; } = string.Empty;

    public string? SellerGstNumber { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public DateTime PurchaseDate { get; set; }

    public DateTime DueDate { get; set; }

    public string Currency { get; set; } = string.Empty;

    public List<PublicInvoiceItemDto> Items
    { get; set; } = new();

    public decimal SubTotal { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal OutstandingAmount { get; set; }

    public decimal PendingVerificationAmount { get; set; }

    public string PaymentStatus { get; set; } = string.Empty;

    public PublicPaymentInstructionsDto? PaymentInstructions
    { get; set; }

    public List<PublicPaymentHistoryDto> PaymentHistory
    { get; set; } = new();
}