using System.ComponentModel.DataAnnotations;

public class RejectPaymentDto
{
    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string Reason { get; set; } = string.Empty;
}