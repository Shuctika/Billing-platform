using MongoDB.Driver;

public interface ICustomerRepository
{
    Task CreateAsync(Customer customer);

    Task<List<Customer>> GetAllAsync(
        string companyId
    );

    Task<Customer?> GetByIdAsync(

        string companyId,
        string customerId
    );

    Task<bool> ExistsByEmailAsync(
        string companyId,
        string email,
        string? excludeCustomerId = null
    );

    Task<bool> UpdateAsync(Customer customer);

    Task<bool> DeactivateAsync(
        string companyId,
        string customerId
    );

    Task<bool> AddCreditAsync(
    string companyId,
    string customerId,
    string currency,
    decimal amount);

    Task<bool> DeductCreditAsync(
        string companyId,
        string customerId,
        string currency,
        decimal amount);
}