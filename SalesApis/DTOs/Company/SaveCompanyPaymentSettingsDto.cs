using System.ComponentModel.DataAnnotations;

public class SaveCompanyPaymentSettingsDto
{
    [Required]
    [StringLength(3, MinimumLength = 3)]
    public string Currency { get; set; } = "GBP";

    [StringLength(150)]
    public string? AccountHolderName { get; set; }

    [StringLength(150)]
    public string? BankName { get; set; }

    [StringLength(50)]
    public string? AccountNumber { get; set; }

    [StringLength(20)]
    public string? IfscCode { get; set; }

    [StringLength(20)]
    public string? SortCode { get; set; }

    [StringLength(34)]
    public string? Iban { get; set; }

    [StringLength(11)]
    public string? SwiftCode { get; set; }

    [StringLength(150)]
    public string? UpiId { get; set; }

    [StringLength(1000)]
    public string? Instructions { get; set; }

    public bool IsActive { get; set; } = true;
}