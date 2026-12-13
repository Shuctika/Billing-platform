public class PublicPaymentSubmissionResponseDto
{
    public string InvoiceNumber { get; set; } =
        string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } =
        string.Empty;

    public string Status { get; set; } =
        string.Empty;

    public DateTime SubmittedAt { get; set; }
}