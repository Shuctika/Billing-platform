public class ProductResponseDto
{
    public string Id { get; set; } = string.Empty;

    public string CompanyId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string ProductCode { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string ItemType { get; set; } = string.Empty;

    public string AccountCode { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public decimal TaxRate { get; set; }

    public bool IsActive { get; set; }
}