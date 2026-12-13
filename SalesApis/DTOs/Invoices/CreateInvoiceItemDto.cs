using System.ComponentModel.DataAnnotations;
using SalesApis.enums;

public class CreateInvoiceItemDto
{
    public string? ProductId { get; set; }

    [StringLength(200)]
    public string? ProductName { get; set; }
    public ItemTypes ItemType { get; set; } = ItemTypes.Product;
    public string? Description { get; set; }

    [Required]
    public string AccountCode { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.001", "1000000")]
    public decimal Quantity { get; set; }

    [Range(typeof(decimal), "0", "1000000000")]
    public decimal UnitPrice { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal TaxRate { get; set; }
}