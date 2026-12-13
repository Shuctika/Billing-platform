public interface IProductRepository
{
    Task<Product?> GetByIdAsync(
        string companyId,
        string productId
    );

    Task<List<Product>> GetByIdsAsync(
        string companyId,
        List<string> productIds
    );
    Task<Product> GetOrCreateAsync(
        Product product
    );
}