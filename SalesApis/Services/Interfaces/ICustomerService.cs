public interface ICustomerService
{
    Task<CustomerResponseDto> CreateAsync(
        string companyId,
        CreateCustomerDto dto
    );

    Task<List<CustomerResponseDto>> GetAllAsync(
        string companyId
    );

    Task<CustomerResponseDto?> GetByIdAsync(
        string companyId,
        string customerId
    );

    Task<bool> UpdateAsync(
        string companyId,
        string customerId,
        UpdateCustomerDto dto
    );

    Task<bool> DeactivateAsync(
        string companyId,
        string customerId
    );
}