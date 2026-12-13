using System.ComponentModel.DataAnnotations;

public class CreateInvoiceDto
{
    public string CustomerId { get; set; } = string.Empty;
    public CreateCustomerDto? NewCustomer { get; set; }
    [Required]
    public DateTime? PurchaseDate { get; set; }

    [Required]
    public DateTime? DueDate { get; set; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "GBP";

    [Required]
    [MinLength(1, ErrorMessage =
        "At least one invoice item is required.")]
    public List<CreateInvoiceItemDto> Items { get; set; }
        = new();

    public string? Notes { get; set; }
}