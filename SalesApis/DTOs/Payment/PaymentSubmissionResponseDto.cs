public class PaymentSubmissionResponseDto
{
    public string Id { get; set; } = string.Empty;

    public string CompanyId { get; set; } = string.Empty;

    public string InvoiceId { get; set; } = string.Empty;

    public string InvoiceNumber { get; set; } = string.Empty;

    public string CustomerId { get; set; } = string.Empty;

    public string Currency { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime PaidOn { get; set; }

    public string Method { get; set; } = string.Empty;

    public string? ReferenceNumber { get; set; }

    public string PayerName { get; set; } = string.Empty;

    public string? PayerEmail { get; set; }

    public string? PayerPhone { get; set; }

    public string? Remarks { get; set; }

    public bool HasProof { get; set; }

    public List<AllocationLine> SuggestedAllocations
    { get; set; } = new();

    public string Status { get; set; } = string.Empty;

    public string? RejectReason { get; set; }

    public string? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public string? ReceiptId { get; set; }

    public DateTime CreatedAt { get; set; }
}