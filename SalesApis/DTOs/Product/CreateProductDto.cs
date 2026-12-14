using System.ComponentModel.DataAnnotations;
using SalesApis.enums;

public class CreateProductDto
{
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Product code is required.")]
    [StringLength(50)]
    public string ProductCode { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [EnumDataType(typeof(ItemTypes))]
    public ItemTypes ItemType { get; set; } = ItemTypes.Product;

    [Required(ErrorMessage = "Account code is required.")]
    [StringLength(50)]
    public string AccountCode { get; set; } = string.Empty;

    [Range(0, 1000000000)]
    public decimal UnitPrice { get; set; }

    [Range(0, 100)]
    public decimal TaxRate { get; set; }
}