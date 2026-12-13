using MongoDB.Bson;
using SalesApis.Repository.Interfaces;

public class CustomerService(
    ICustomerRepository customerRepository,
    ICompanyRepository companyRepository
) : ICustomerService
{
    private readonly ICustomerRepository _customers =
        customerRepository;

    private readonly ICompanyRepository _companies =
        companyRepository;

    // CREATE CUSTOMER
    public async Task<CustomerResponseDto> CreateAsync(
        string companyId,
        CreateCustomerDto dto)
    {
        await ValidateCompanyAsync(companyId);

        var email = NormalizeEmail(dto.Email);

        if (email != null &&
            await _customers.ExistsByEmailAsync(
                companyId, email))
        {
            throw new InvalidOperationException(
                "A customer with this email already exists."
            );
        }

        var customer = new Customer
        {
            CompanyId = companyId,
            Name = dto.Name.Trim(),
            Email = email,
            Phone = dto.Phone?.Trim(),
            GstNumber = dto.GstNumber?.Trim(),
            BillingAddress = dto.BillingAddress.Trim(),
            IsActive = true
        };

        await _customers.CreateAsync(customer);

        return MapToDto(customer);
    }

    // GET ALL CUSTOMERS
    public async Task<List<CustomerResponseDto>> GetAllAsync(
        string companyId)
    {
        await ValidateCompanyAsync(companyId);

        var customers = await _customers
            .GetAllAsync(companyId);

        return customers.Select(MapToDto).ToList();
    }

    // GET CUSTOMER BY ID
    public async Task<CustomerResponseDto?> GetByIdAsync(
        string companyId,
        string customerId)
    {
        await ValidateCompanyAsync(companyId);

        ValidateObjectId(customerId, nameof(customerId));

        var customer = await _customers.GetByIdAsync(
            companyId,
            customerId
        );

        return customer == null
            ? null
            : MapToDto(customer);
    }

    // UPDATE CUSTOMER
    public async Task<bool> UpdateAsync(
        string companyId,
        string customerId,
        UpdateCustomerDto dto)
    {
        await ValidateCompanyAsync(companyId);

        ValidateObjectId(customerId, nameof(customerId));

        var customer = await _customers.GetByIdAsync(
            companyId,
            customerId
        );

        if (customer == null)
            return false;

        var email = NormalizeEmail(dto.Email);

        if (email != null &&
            await _customers.ExistsByEmailAsync(
                companyId,
                email,
                customerId))
        {
            throw new InvalidOperationException(
                "A customer with this email already exists."
            );
        }

        customer.Name = dto.Name.Trim();
        customer.Email = email;
        customer.Phone = dto.Phone?.Trim();
        customer.GstNumber = dto.GstNumber?.Trim();
        customer.BillingAddress = dto.BillingAddress.Trim();

        return await _customers.UpdateAsync(customer);
    }

    // DEACTIVATE CUSTOMER
    public async Task<bool> DeactivateAsync(
        string companyId,
        string customerId)
    {
        await ValidateCompanyAsync(companyId);

        ValidateObjectId(customerId, nameof(customerId));

        return await _customers.DeactivateAsync(
            companyId,
            customerId
        );
    }

    // VALIDATE SELLER COMPANY
    private async Task ValidateCompanyAsync(string companyId)
    {
        ValidateObjectId(companyId, nameof(companyId));

        var company = await _companies.GetByIdAsync(companyId);

        if (company == null || !company.IsActive)
        {
            throw new KeyNotFoundException(
                "Active company not found."
            );
        }
    }

    // VALIDATE MONGODB OBJECT ID
    private static void ValidateObjectId(
    string id,
    string fieldName)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            throw new ArgumentException(
                $"Invalid {fieldName}: '{id}'."
            );
        }
    }

    // NORMALIZE EMAIL
    private static string? NormalizeEmail(string? email)
    {
        return string.IsNullOrWhiteSpace(email)
            ? null
            : email.Trim().ToLowerInvariant();
    }

    // ENTITY TO RESPONSE DTO
    private static CustomerResponseDto MapToDto(
        Customer customer)
    {
        return new CustomerResponseDto
        {
            Id = customer.Id,
            CompanyId = customer.CompanyId,
            Name = customer.Name,
            Email = customer.Email,
            Phone = customer.Phone,
            GstNumber = customer.GstNumber,
            BillingAddress = customer.BillingAddress,
            IsActive = customer.IsActive
        };
    }
}