public class CustomerResponseDto
{
    public string Id { get; set; } = string.Empty;

    public string CompanyId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public string? GstNumber { get; set; }

    public string BillingAddress { get; set; } = string.Empty;

    public bool IsActive { get; set; }
    public class CustomerCreditResponseDto
    {
        public string Currency { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }

    public List<CustomerCreditResponseDto> CreditBalances
    { get; set; } = new();
}