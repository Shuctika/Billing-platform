using System.ComponentModel.DataAnnotations;

public class ReorderInvoiceItemsDto
{
    [Required]
    [MinLength(1)]
    public List<string> ItemIds { get; set; } = new();

    [Range(1, int.MaxValue)]
    public int Version { get; set; }
}   