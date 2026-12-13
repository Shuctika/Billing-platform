using System.ComponentModel.DataAnnotations;

public class AddInvoiceItemDto : CreateInvoiceItemDto
{
    [Range(1, int.MaxValue)]
    public int Version { get; set; }
}