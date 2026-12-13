using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using SalesApis.enums;

public class SubmitPaymentDto
{
    [Range(typeof(decimal), "0.01", "1000000000")]
    public decimal Amount { get; set; }

    [Required]
    public DateTime? PaidOn { get; set; }

    [Required]
    [EnumDataType(typeof(PaymentMethod))]
    public PaymentMethod? Method { get; set; }

    [StringLength(100)]
    public string? ReferenceNumber { get; set; }

    //[Required]
    //[StringLength(150)]
    //public string PayerName { get; set; } = string.Empty;

    //[EmailAddress]
    //[StringLength(254)]
    //public string? PayerEmail { get; set; }

    //[Phone]
    //[StringLength(30)]
    //public string? PayerPhone { get; set; }

    [StringLength(1000)]
    public string? Remarks { get; set; }

    public List<AllocationLine> SuggestedAllocations
    { get; set; } = new();

    public IFormFile? ProofFile { get; set; }
}