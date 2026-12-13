using System.ComponentModel.DataAnnotations;

public class UpdateInvoiceDto
{
    [Required]
    public string CustomerId { get; set; } = string.Empty;

    [Required]
    public DateTime? PurchaseDate { get; set; }

    [Required]
    public DateTime? DueDate { get; set; }

    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "GBP";

    public string? Notes { get; set; }

    [Range(1, int.MaxValue)]
    public int Version { get; set; }
}