
using MongoDB.Driver;
using SalesApis.enums;
using SalesApis.Repository.Interfaces;

namespace SalesApis.Repository;

public class ReceiptRepository(
    MongoDbContext context,
    IMongoUnitOfWork unitOfWork)
    : IReceiptRepository
{
    private readonly IMongoCollection<Receipt>
        _receipts = context.Receipts;

    private readonly IMongoUnitOfWork
        _unitOfWork = unitOfWork;

    public Task CreateAsync(Receipt receipt)
    {
        return _receipts.InsertOneAsync(
            _unitOfWork.RequireSession(),
            receipt);
    }

    public async Task<Receipt?> GetByIdAsync(
        string companyId,
        string receiptId)
    {
        var filter = Builders<Receipt>.Filter
            .Where(x =>
                x.CompanyId == companyId &&
                x.Id == receiptId);

        return await Find(filter)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Receipt>> GetAllAsync(
        string companyId,
        string? customerId,
        ReceiptStatus? status,
        int page,
        int pageSize)
    {
        var builder = Builders<Receipt>.Filter;

        var filter = builder.Eq(
            x => x.CompanyId, companyId);

        if (!string.IsNullOrWhiteSpace(customerId))
        {
            filter &= builder.Eq(
                x => x.CustomerId, customerId);
        }

        if (status.HasValue)
        {
            filter &= builder.Eq(
                x => x.Status, status.Value);
        }

        return await Find(filter)
            .SortByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .Skip(checked((page - 1) * pageSize))
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<Receipt?> GetBySubmissionIdAsync(
        string companyId,
        string submissionId)
    {
        var filter = Builders<Receipt>.Filter
            .Where(x =>
                x.CompanyId == companyId &&
                x.PaymentSubmissionId == submissionId);

        return await Find(filter)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Receipt>> GetByInvoiceIdAsync(
        string companyId,
        string invoiceId)
    {
        var builder = Builders<Receipt>.Filter;

        var filter = builder.And(

            builder.Eq(
                x => x.CompanyId, companyId),

            builder.ElemMatch(
                x => x.Allocations,
                allocation =>
                    allocation.InvoiceId == invoiceId),

            builder.In(
                x => x.Status,
                new[]
                {
                    ReceiptStatus.Draft,
                    ReceiptStatus.Issued
                })
        );

        return await Find(filter)
            .SortByDescending(x => x.ReceiptDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }

    // ================= UPDATE DRAFT =================

    public async Task<bool> UpdateAsync(
        Receipt receipt,
        int expectedVersion)
    {
        var filter = Builders<Receipt>.Filter
            .Where(x =>
                x.CompanyId == receipt.CompanyId &&
                x.Id == receipt.Id &&
                x.Version == expectedVersion &&
                x.Status == ReceiptStatus.Draft);

        var now = DateTime.UtcNow;

        var update = Builders<Receipt>.Update

            .Set(x => x.Allocations,
                receipt.Allocations)

            .Set(x => x.UnallocatedAmount,
                receipt.UnallocatedAmount)

            .Set(x => x.Notes, receipt.Notes)

            .Set(x => x.UpdatedAt, now)

            .Inc(x => x.Version, 1);

        var result = await _receipts.UpdateOneAsync(
            _unitOfWork.RequireSession(),
            filter,
            update);

        if (result.MatchedCount == 0)
            return false;

        receipt.Version = expectedVersion + 1;
        receipt.UpdatedAt = now;

        return true;
    }

    public async Task<bool> IssueAsync(
        string companyId,
        string receiptId,
        int expectedVersion)
    {
        var filter = Builders<Receipt>.Filter
            .Where(x =>
                x.CompanyId == companyId &&
                x.Id == receiptId &&
                x.Version == expectedVersion &&
                x.Status == ReceiptStatus.Draft);

        var update = Builders<Receipt>.Update

            .Set(x => x.Status,
                ReceiptStatus.Issued)

            .Set(x => x.UpdatedAt, DateTime.UtcNow)

            .Inc(x => x.Version, 1);

        var session = _unitOfWork.Session;

        var result = session is not null

            ? await _receipts.UpdateOneAsync(
                session, filter, update)

            : await _receipts.UpdateOneAsync(
                filter, update);

        return result.MatchedCount > 0;
    }

    private IFindFluent<Receipt, Receipt> Find(
        FilterDefinition<Receipt> filter)
    {
        var session = _unitOfWork.Session;

        return session is not null
            ? _receipts.Find(session, filter)
            : _receipts.Find(filter);
    }
}
