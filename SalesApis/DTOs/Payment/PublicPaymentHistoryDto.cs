public class PublicPaymentHistoryDto
{
    public DateTime PaidOn { get; set; }

    public decimal Amount { get; set; }

    public string Method { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
}