using System.ComponentModel.DataAnnotations;

public class UpdateCompanyDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string Phone { get; set; } = string.Empty;

    public string? GstNumber { get; set; }

    [Required]
    public string Address { get; set; } = string.Empty;
}