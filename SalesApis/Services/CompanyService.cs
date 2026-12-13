
using MongoDB.Bson;
using SalesApis.Repository;
using SalesApis.Repository.Interfaces;

public class CompanyService(ICompanyRepository repository)
    : ICompanyService
{
    private readonly ICompanyRepository _repository = repository;

    public async Task<CompanyResponseDto> CreateCompanyAsync(
        CreateCompanyDto dto)
    {
        string companyCode = dto.CompanyCode.Trim().ToUpperInvariant();
        string email = dto.Email.Trim().ToLowerInvariant();

        bool exists = await _repository
            .ExistsByCodeAndEmailAsync(companyCode, email);

        if (exists)
        {
            throw new InvalidOperationException(
                "Company code or email already exists.");
        }

        var company = new Company
        {
            Name = dto.Name.Trim(),
            CompanyCode = companyCode,
            Email = email,
            Phone = dto.Phone.Trim(),
            GstNumber = Normalize(dto.GstNumber),
            Address = dto.Address.Trim()
        };

        await _repository.CreateCompanyAsync(company);

        return MapToDto(company);
    }

    public async Task<List<CompanyResponseDto>> GetAllAsync()
    {
        var companies = await _repository.GetAllAsync();

        return companies
            .Select(MapToDto)
            .ToList();
    }

    public async Task<CompanyResponseDto?> GetByIdAsync(
        string id)
    {
        ValidateId(id);

        var company = await _repository.GetByIdAsync(id);

        return company == null
            ? null
            : MapToDto(company);
    }

    public async Task<bool> UpdateAsync(
        string id,
        UpdateCompanyDto dto)
    {
        ValidateId(id);

        var company = await _repository.GetByIdAsync(id);

        if (company == null)
            return false;

        company.Name = dto.Name.Trim();
        company.Email = dto.Email.Trim().ToLowerInvariant();
        company.Phone = dto.Phone.Trim();
        company.GstNumber = Normalize(dto.GstNumber);
        company.Address = dto.Address.Trim();

        return await _repository.UpdateAsync(company);
    }

    public async Task<bool> DeactivateAsync(string id)
    {
        ValidateId(id);

        return await _repository.DeactivateAsync(id);
    }

    // ================= PAYMENT SETTINGS =================

    public async Task<List<CompanyPaymentSettings>>
        GetPaymentSettingsAsync(string companyId)
    {
        ValidateId(companyId);

        var settings = await _repository
            .GetPaymentSettingsAsync(companyId);

        if (settings is null)
        {
            throw new KeyNotFoundException(
                "Active company not found.");
        }

        return settings;
    }

    public async Task<CompanyPaymentSettings>
        SavePaymentSettingsAsync(
            string companyId,
            SaveCompanyPaymentSettingsDto dto)
    {
        ValidateId(companyId);

        var currency = dto.Currency.Trim().ToUpperInvariant();

        ValidatePaymentSettings(dto, currency);

        var settings = new CompanyPaymentSettings
        {
            Currency = currency,

            AccountHolderName = Normalize(dto.AccountHolderName),

            BankName = Normalize(dto.BankName),

            AccountNumber = Normalize(dto.AccountNumber),

            IfscCode = Normalize(dto.IfscCode)?.ToUpperInvariant(),

            SortCode = Normalize(dto.SortCode),

            Iban = Normalize(dto.Iban)?.ToUpperInvariant(),

            SwiftCode = Normalize(dto.SwiftCode)?.ToUpperInvariant(),

            UpiId = Normalize(dto.UpiId),

            Instructions = Normalize(dto.Instructions),

            IsActive = dto.IsActive
        };

        var saved = await _repository
            .SavePaymentSettingsAsync(companyId, settings);

        if (!saved)
        {
            throw new KeyNotFoundException(
                "Active company not found.");
        }

        return settings;
    }

    // ================= VALIDATION =================

    private static void ValidateId(string id)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            throw new ArgumentException(
                "Invalid company ID.");
        }
    }

    private static void ValidatePaymentSettings(
        SaveCompanyPaymentSettingsDto dto,
        string currency)
    {
        if (currency is not ("GBP" or "INR" or "USD" or "EUR"))
        {
            throw new ArgumentException(
                "Unsupported currency.");
        }

        if (!dto.IsActive)
            return;

        bool hasUpi =
            !string.IsNullOrWhiteSpace(dto.UpiId);

        bool hasBankDetails =
            !string.IsNullOrWhiteSpace(dto.AccountNumber) ||
            !string.IsNullOrWhiteSpace(dto.Iban);

        if (!hasUpi && !hasBankDetails)
        {
            throw new ArgumentException(
                "Provide at least one payment method.");
        }

        if (hasUpi && currency != "INR")
        {
            throw new ArgumentException(
                "UPI is currently supported only for INR.");
        }

        if (hasBankDetails)
        {
            if (string.IsNullOrWhiteSpace(dto.AccountHolderName))
            {
                throw new ArgumentException(
                    "Account holder name is required.");
            }

            if (string.IsNullOrWhiteSpace(dto.BankName))
            {
                throw new ArgumentException(
                    "Bank name is required.");
            }

            if (currency == "INR" &&
                (string.IsNullOrWhiteSpace(dto.IfscCode) ||
                 string.IsNullOrWhiteSpace(dto.AccountNumber)))
            {
                throw new ArgumentException(
                    "Account number and IFSC are required.");
            }

            if (currency == "GBP" &&
                string.IsNullOrWhiteSpace(dto.Iban) &&
                (string.IsNullOrWhiteSpace(dto.SortCode) ||
                 string.IsNullOrWhiteSpace(dto.AccountNumber)))
            {
                throw new ArgumentException(
                    "Provide an IBAN or account number and sort code.");
            }
        }
    }

    // ================= HELPER METHODS =================

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static CompanyResponseDto MapToDto(Company company)
    {
        return new CompanyResponseDto
        {
            Id = company.Id,
            Name = company.Name,
            CompanyCode = company.CompanyCode,
            Email = company.Email,
            Phone = company.Phone,
            GstNumber = company.GstNumber,
            Address = company.Address,
            IsActive = company.IsActive
        };
    }
}
