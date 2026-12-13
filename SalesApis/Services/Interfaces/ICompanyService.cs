public interface ICompanyService
{
    Task<CompanyResponseDto> CreateCompanyAsync(
        CreateCompanyDto dto
    );

    Task<List<CompanyResponseDto>> GetAllAsync();
    Task<CompanyResponseDto?> GetByIdAsync(
        string id
    );
    Task<bool> UpdateAsync(
        string id,
        UpdateCompanyDto dto
    );

    Task<bool> DeactivateAsync(string id);
    Task<List<CompanyPaymentSettings>> GetPaymentSettingsAsync(
    string companyId);

    Task<CompanyPaymentSettings> SavePaymentSettingsAsync(
        string companyId,
        SaveCompanyPaymentSettingsDto dto);
}