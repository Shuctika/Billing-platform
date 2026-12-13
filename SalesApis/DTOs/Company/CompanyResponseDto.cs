public class CompanyResponseDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string CompanyCode { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string? GstNumber { get; set; }

    public string Address { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}