using System.ComponentModel.DataAnnotations;

public class UpdateCustomerDto
{
    [Required(ErrorMessage = "Customer name is required.")]
    public string Name { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Invalid phone number.")]
    public string? Phone { get; set; }

    public string? GstNumber { get; set; }

    [Required(ErrorMessage = "Billing address is required.")]
    public string BillingAddress { get; set; } = string.Empty;
}