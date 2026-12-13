using MongoDB.Driver;
using SalesApis.Repository.Interfaces;
using SalesApis.Repository;

public class ProductRepository(
    MongoDbContext context
) : IProductRepository
{
    private readonly IMongoCollection<Product> _products =
        context.Products;

    public async Task<Product?> GetByIdAsync(
        string companyId,
        string productId)
    {
        return await _products.Find(x =>
            x.CompanyId == companyId &&
            x.Id == productId &&
            x.IsActive
        ).FirstOrDefaultAsync();
    }

    public async Task<List<Product>> GetByIdsAsync(
        string companyId,
        List<string> productIds)
    {
        var filter = Builders<Product>.Filter.Where(x =>
            x.CompanyId == companyId &&
            x.IsActive
        );

        filter &= Builders<Product>.Filter.In(
            x => x.Id,
            productIds
        );

        return await _products
            .Find(filter)
            .ToListAsync();
    }

    public async Task<Product> GetOrCreateAsync(
    Product product)
    {
        var filter = Builders<Product>.Filter.And(

            Builders<Product>.Filter.Eq(
                x => x.CompanyId,
                product.CompanyId
            ),

            Builders<Product>.Filter.Eq(
                x => x.NormalizedName,
                product.NormalizedName
            )
        );

        var update = Builders<Product>.Update

            .SetOnInsert(x => x.Id, product.Id)

            .SetOnInsert(
                x => x.CompanyId,
                product.CompanyId
            )

            .SetOnInsert(
                x => x.Name,
                product.Name
            )

            .SetOnInsert(
                x => x.NormalizedName,
                product.NormalizedName
            )

            .SetOnInsert(
                x => x.ProductCode,
                product.ProductCode
            )

            .SetOnInsert(
                x => x.Description,
                product.Description
            )

            .SetOnInsert(
                x => x.ItemType,
                product.ItemType
            )

            .SetOnInsert(
                x => x.AccountCode,
                product.AccountCode
            )

            .SetOnInsert(
                x => x.UnitPrice,
                product.UnitPrice
            )

            .SetOnInsert(
                x => x.TaxRate,
                product.TaxRate
            )

            .SetOnInsert(x => x.IsActive, true)

            .SetOnInsert(
                x => x.CreatedAt,
                DateTime.UtcNow
            );

        var options = new FindOneAndUpdateOptions<Product>
        {
            IsUpsert = true,
            ReturnDocument = ReturnDocument.After
        };

        try
        {
            return await _products.FindOneAndUpdateAsync(
                filter,
                update,
                options
            );
        }
        catch (MongoCommandException ex)
            when (ex.Code == 11000)
        {
            var existing = await _products
                .Find(filter)
                .FirstOrDefaultAsync();

            if (existing != null)
                return existing;

            throw;
        }
    }
}