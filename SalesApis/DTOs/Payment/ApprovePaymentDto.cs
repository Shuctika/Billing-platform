using System.ComponentModel.DataAnnotations;

public class ApprovePaymentDto
{
    [Required]
    public List<AllocationLine> Allocations
    { get; set; } = new();

    [StringLength(1000)]
    public string? Notes { get; set; }
}