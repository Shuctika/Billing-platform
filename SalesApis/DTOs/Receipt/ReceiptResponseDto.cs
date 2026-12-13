public class ReceiptResponseDto
{
    public string Id { get; set; } = string.Empty;

    public string CompanyId { get; set; } = string.Empty;

    public string ReceiptNumber { get; set; } = string.Empty;

    public string? PaymentSubmissionId { get; set; }

    public string CustomerId { get; set; } = string.Empty;

    public string CustomerName { get; set; } = string.Empty;

    public DateTime ReceiptDate { get; set; }

    public string Currency { get; set; } = string.Empty;

    public decimal ReceivedAmount { get; set; }

    public decimal AllocatedAmount { get; set; }

    public decimal UnallocatedAmount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;

    public string? TransactionReference { get; set; }

    public List<AllocationLine> Allocations
    { get; set; } = new();

    public string ReceiptStatus { get; set; } = string.Empty;

    public string? Notes { get; set; }

    public int Version { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }
}