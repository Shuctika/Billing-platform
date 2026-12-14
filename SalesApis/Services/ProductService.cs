using MongoDB.Bson;
using SalesApis.enums;
using SalesApis.Repository;
using SalesApis.Repository.Interfaces;
using SalesApis.Services.Interfaces;

namespace SalesApis.Services;

public class ProductService(
    IProductRepository productRepository,
    ICompanyRepository companyRepository
) : IProductService
{
    private readonly IProductRepository _products = productRepository;
    private readonly ICompanyRepository _companies = companyRepository;

    // CREATE PRODUCT
    public async Task<ProductResponseDto> CreateAsync(
        string companyId,
        CreateProductDto dto)
    {
        await ValidateCompanyAsync(companyId);

        ValidateProductData(
            dto.Name,
            dto.ProductCode,
            dto.AccountCode,
            dto.UnitPrice,
            dto.TaxRate,
            dto.ItemType);

        var normalizedCode = Normalize(dto.ProductCode);
        var normalizedName = Normalize(dto.Name);

        // Check duplicate product code
        var codeExists = await _products.ExistsByProductCodeAsync(
            companyId,
            normalizedCode);

        if (codeExists)
        {
            throw new InvalidOperationException(
                "Product code already exists.");
        }

        // Check duplicate product name
        var nameExists = await _products.ExistsByNormalizedNameAsync(
            companyId,
            normalizedName);

        if (nameExists)
        {
            throw new InvalidOperationException(
                "A product with this name already exists.");
        }

        var productId = ObjectId.GenerateNewId().ToString();

        var product = new Product
        {
            Id = productId,
            CompanyId = companyId,

            Name = dto.Name.Trim(),
            ProductCode = normalizedCode,
            NormalizedName = normalizedName,

            Description = dto.Description?.Trim(),
            ItemType = dto.ItemType,
            AccountCode = dto.AccountCode.Trim(),

            UnitPrice = dto.UnitPrice,
            TaxRate = dto.TaxRate,

            IsActive = true
        };

        await _products.CreateAsync(product);

        return MapToDto(product);
    }

    // GET ALL PRODUCTS
    public async Task<List<ProductResponseDto>> GetAllAsync(
        string companyId)
    {
        await ValidateCompanyAsync(companyId);

        var products = await _products.GetAllAsync(companyId);

        return products.Select(MapToDto).ToList();
    }

    // GET PRODUCT BY ID
    public async Task<ProductResponseDto?> GetByIdAsync(
        string companyId,
        string productId)
    {
        await ValidateCompanyAsync(companyId);
        ValidateProductId(productId);

        var product = await _products.GetByIdAsync(
            companyId,
            productId);

        return product is null ? null : MapToDto(product);
    }

    // UPDATE PRODUCT
    public async Task<ProductResponseDto> UpdateAsync(
        string companyId,
        string productId,
        UpdateProductDto dto)
    {
        await ValidateCompanyAsync(companyId);
        ValidateProductId(productId);

        ValidateProductData(
            dto.Name,
            dto.ProductCode,
            dto.AccountCode,
            dto.UnitPrice,
            dto.TaxRate,
            dto.ItemType);

        var product = await _products.GetByIdAsync(
            companyId,
            productId);

        if (product is null)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        var normalizedCode = Normalize(dto.ProductCode);
        var normalizedName = Normalize(dto.Name);

        // Check duplicate product code
        var codeExists = await _products.ExistsByProductCodeAsync(
            companyId,
            normalizedCode,
            productId);

        if (codeExists)
        {
            throw new InvalidOperationException(
                "Product code already exists.");
        }

        // Check duplicate product name
        var nameExists = await _products.ExistsByNormalizedNameAsync(
            companyId,
            normalizedName,
            productId);

        if (nameExists)
        {
            throw new InvalidOperationException(
                "A product with this name already exists.");
        }

        product.Name = dto.Name.Trim();
        product.ProductCode = normalizedCode;
        product.NormalizedName = normalizedName;

        product.Description = dto.Description?.Trim();
        product.ItemType = dto.ItemType;
        product.AccountCode = dto.AccountCode.Trim();

        product.UnitPrice = dto.UnitPrice;
        product.TaxRate = dto.TaxRate;

        var isUpdated = await _products.UpdateAsync(product);

        if (!isUpdated)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        return MapToDto(product);
    }

    // DEACTIVATE PRODUCT
    public async Task<bool> DeactivateAsync(
        string companyId,
        string productId)
    {
        await ValidateCompanyAsync(companyId);
        ValidateProductId(productId);

        var product = await _products.GetByIdAsync(
            companyId,
            productId);

        if (product is null)
        {
            throw new KeyNotFoundException("Product not found.");
        }

        return await _products.DeactivateAsync(
            companyId,
            productId);
    }

    // VALIDATE COMPANY
    private async Task ValidateCompanyAsync(string companyId)
    {
        if (!ObjectId.TryParse(companyId, out _))
        {
            throw new ArgumentException("Invalid company ID.");
        }

        var company = await _companies.GetByIdAsync(companyId);

        if (company is null || !company.IsActive)
        {
            throw new KeyNotFoundException("Active company not found.");
        }
    }

    // VALIDATE PRODUCT ID
    private static void ValidateProductId(string productId)
    {
        if (!ObjectId.TryParse(productId, out _))
        {
            throw new ArgumentException("Invalid product ID.");
        }
    }

    // VALIDATE PRODUCT DATA
    private static void ValidateProductData(
        string name,
        string productCode,
        string accountCode,
        decimal unitPrice,
        decimal taxRate,
        ItemTypes itemType)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.");

        if (string.IsNullOrWhiteSpace(productCode))
            throw new ArgumentException("Product code is required.");

        if (string.IsNullOrWhiteSpace(accountCode))
            throw new ArgumentException("Account code is required.");

        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative.");

        if (taxRate is < 0 or > 100)
            throw new ArgumentException(
                "Tax rate must be between 0 and 100.");

        if (!Enum.IsDefined(typeof(ItemTypes), itemType))
            throw new ArgumentException("Invalid item type.");
    }

    // NORMALIZE VALUES
    private static string Normalize(string value)
    {
        return value.Trim().ToUpperInvariant();
    }

    // MAP PRODUCT TO DTO
    private static ProductResponseDto MapToDto(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            CompanyId = product.CompanyId,

            Name = product.Name,
            ProductCode = product.ProductCode,
            Description = product.Description,

            ItemType = product.ItemType.ToString(),
            AccountCode = product.AccountCode,

            UnitPrice = product.UnitPrice,
            TaxRate = product.TaxRate,

            IsActive = product.IsActive
        };
    }
}