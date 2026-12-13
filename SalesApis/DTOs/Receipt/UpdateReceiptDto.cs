using System.ComponentModel.DataAnnotations;

public class UpdateReceiptDto
{
    [Required]
    public List<AllocationLine> Allocations
    { get; set; } = new();

    [StringLength(1000)]
    public string? Notes { get; set; }

    [Range(1, int.MaxValue)]
    public int Version { get; set; }
}