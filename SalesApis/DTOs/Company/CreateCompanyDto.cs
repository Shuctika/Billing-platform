using System.ComponentModel.DataAnnotations;

public class CreateCompanyDto
{
    [Required(ErrorMessage = "Company name is required.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Company code is required.")]
    public string CompanyCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    public string Phone { get; set; } = string.Empty;

    public string? GstNumber { get; set; }

    [Required(ErrorMessage = "Address is required.")]
    public string Address { get; set; } = string.Empty;
}