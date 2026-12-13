namespace SalesApis.Repository.Interfaces
{
    public interface ICompanyRepository
    {
        Task CreateCompanyAsync(Company company);
        Task<List<Company>> GetAllAsync();
        
        Task<Company?> GetByIdAsync(string id);
        Task<bool> ExistsByCodeAndEmailAsync(string code,string email);
        Task<bool> UpdateAsync(Company company);
        Task<bool> DeactivateAsync(string id);
        Task<List<CompanyPaymentSettings>> GetPaymentSettingsAsync(
    string companyId);

        Task<bool> SavePaymentSettingsAsync(
            string companyId,
            CompanyPaymentSettings settings);
    }
}
