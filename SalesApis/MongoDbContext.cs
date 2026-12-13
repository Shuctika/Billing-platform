
using MongoDB.Driver;

namespace SalesApis.Repository;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public IMongoClient Client { get; }

    public MongoDbContext(IConfiguration configuration)
    {
        var connectionString =
            configuration["MongoDb:ConnectionString"]
            ?? throw new InvalidOperationException(
                "MongoDB connection string is missing.");

        var databaseName =
            configuration["MongoDb:DatabaseName"]
            ?? throw new InvalidOperationException(
                "MongoDB database name is missing.");

        Client = new MongoClient(connectionString);

        _database = Client.GetDatabase(databaseName);
    }

    public IMongoCollection<Company> Companies
        => _database.GetCollection<Company>("companies");

    public IMongoCollection<Customer> Customers
        => _database.GetCollection<Customer>("customers");

    public IMongoCollection<Product> Products
        => _database.GetCollection<Product>("products");

    public IMongoCollection<Invoice> Invoices
        => _database.GetCollection<Invoice>("invoices");

    public IMongoCollection<Receipt> Receipts
        => _database.GetCollection<Receipt>("receipts");

    public IMongoCollection<DocumentCounter> DocumentCounters
        => _database.GetCollection<DocumentCounter>(
            "documentCounters");

    public IMongoCollection<PaymentSubmission> PaymentSubmissions
        => _database.GetCollection<PaymentSubmission>(
            "paymentSubmissions");
}
