public interface IProductRepository
{
    Task CreateAsync(Product product);

    Task<List<Product>> GetAllAsync(string companyId);

    Task<Product?> GetByIdAsync(
        string companyId,
        string productId
    );

    Task<List<Product>> GetByIdsAsync(
        string companyId,
        List<string> productIds
    );

    Task<bool> ExistsByProductCodeAsync(
        string companyId,
        string productCode,
        string? excludeProductId = null
    );

    Task<bool> UpdateAsync(Product product);

    Task<bool> DeactivateAsync(
        string companyId,
        string productId
    );

    Task<Product> GetOrCreateAsync(Product product);
    Task<bool> ExistsByNormalizedNameAsync(
    string companyId,
    string normalizedName,
    string? excludeProductId = null
);
}