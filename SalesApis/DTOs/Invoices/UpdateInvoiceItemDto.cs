using System.ComponentModel.DataAnnotations;

public class UpdateInvoiceItemDto : CreateInvoiceItemDto
{
    [Range(1, int.MaxValue)]
    public int Version { get; set; }
}