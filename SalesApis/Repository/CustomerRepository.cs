using MongoDB.Driver;
using SalesApis.Repository.Interfaces;
using SalesApis.Repository;

public class CustomerRepository(
    IMongoUnitOfWork unitOfWork,
    MongoDbContext context
) : ICustomerRepository
{
    private readonly IMongoUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMongoCollection<Customer> _customers =
        context.Customers;

    // CREATE CUSTOMER
    public Task CreateAsync(Customer customer)
    {
        var session = _unitOfWork.Session;

        return session is not null

            ? _customers.InsertOneAsync(
                session, customer)

            : _customers.InsertOneAsync(customer);
    }                                                                               

    // GET ALL ACTIVE CUSTOMERS
    public async Task<List<Customer>> GetAllAsync(
        string companyId)
    {
        return await _customers
            .Find(x =>
                x.CompanyId == companyId &&
                x.IsActive)
            .SortBy(x => x.Name)
            .ToListAsync();
    }

    // GET CUSTOMER BY ID
    public async Task<Customer?> GetByIdAsync(
    string companyId,
    string customerId)
{
    var filter = Builders<Customer>.Filter
        .Where(x =>
            x.CompanyId == companyId &&
            x.Id == customerId);

    return await _customers.Find(filter)
        .FirstOrDefaultAsync();
}

    // CHECK DUPLICATE EMAIL
    public async Task<bool> ExistsByEmailAsync(
        string companyId,
        string email,
        string? excludeCustomerId = null)
    {
        var filter = Builders<Customer>.Filter.Where(x =>
            x.CompanyId == companyId &&
            x.Email == email
        );

        if (excludeCustomerId != null)
        {
            filter &= Builders<Customer>.Filter
                .Ne(x => x.Id, excludeCustomerId);
        }

        return await _customers
            .Find(filter)
            .AnyAsync();
    }

    // UPDATE CUSTOMER
    public async Task<bool> UpdateAsync(Customer customer)
    {
        var filter = Builders<Customer>.Filter.Where(x =>
            x.CompanyId == customer.CompanyId &&
            x.Id == customer.Id &&
            x.IsActive
        );

        var update = Builders<Customer>.Update
            .Set(x => x.Name, customer.Name)
            .Set(x => x.Email, customer.Email)
            .Set(x => x.Phone, customer.Phone)
            .Set(x => x.GstNumber, customer.GstNumber)
            .Set(x => x.BillingAddress, customer.BillingAddress)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        var result = await _customers.UpdateOneAsync(
            filter,
            update
        );

        return result.MatchedCount > 0;
    }

    public async Task<bool> DeactivateAsync(
        string companyId,
        string customerId)
    {
        var filter = Builders<Customer>.Filter.Where(x =>
            x.CompanyId == companyId &&
            x.Id == customerId &&
            x.IsActive
        );

        var update = Builders<Customer>.Update
            .Set(x => x.IsActive, false)
            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        var result = await _customers.UpdateOneAsync(
            filter,
            update
        );

        return result.ModifiedCount > 0;
    }


    public async Task<bool> AddCreditAsync(
        string companyId,
        string customerId,
        string currency,
        decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Credit amount must be positive.");
        }

        var session = _unitOfWork.RequireSession();

        var builder = Builders<Customer>.Filter;

        var customerFilter = builder.Where(x =>
            x.CompanyId == companyId &&
            x.Id == customerId);

        var currencyFilter = builder.ElemMatch(
            x => x.CreditBalances,
            credit => credit.Currency == currency);

        var existingFilter = builder.And(
            customerFilter,
            currencyFilter);

        // ================= EXISTING CURRENCY =================

        var incrementUpdate = Builders<Customer>.Update

            .Inc("creditBalances.$.balance", amount)

            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        var result = await _customers.UpdateOneAsync(
            session,
            existingFilter,
            incrementUpdate);

        if (result.MatchedCount > 0)
            return true;

        // ================= NEW CURRENCY =================

        var insertFilter = builder.And(
            customerFilter,
            builder.Not(currencyFilter));

        var credit = new CustomerCredit
        {
            Currency = currency,
            Balance = amount
        };

        var insertUpdate = Builders<Customer>.Update

            .Push(x => x.CreditBalances, credit)

            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        var insertResult = await _customers.UpdateOneAsync(
            session,
            insertFilter,
            insertUpdate);

        return insertResult.MatchedCount > 0;
    }


    public async Task<bool> DeductCreditAsync(
        string companyId,
        string customerId,
        string currency,
        decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException(
                "Deduction amount must be positive.");
        }

        var builder = Builders<Customer>.Filter;

        var filter = builder.And(

            builder.Eq(
                x => x.CompanyId, companyId),

            builder.Eq(
                x => x.Id, customerId),

            builder.ElemMatch(
                x => x.CreditBalances,
                credit =>
                    credit.Currency == currency &&
                    credit.Balance >= amount)
        );

        var update = Builders<Customer>.Update

            .Inc("creditBalances.$.balance", -amount)

            .Set(x => x.UpdatedAt, DateTime.UtcNow);

        var result = await _customers.UpdateOneAsync(
            _unitOfWork.RequireSession(),
            filter,
            update);

        return result.MatchedCount > 0;
    }


}