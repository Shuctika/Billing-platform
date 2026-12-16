
using MongoDB.Driver;
using SalesApis.enums;
using SalesApis.Repository.Interfaces;

namespace SalesApis.Repository;

public class InvoiceRepository(
    MongoDbContext context,
    IMongoUnitOfWork unitOfWork)
    : IInvoiceRepository
{
    private readonly IMongoCollection<Invoice>
        _invoices = context.Invoices;

    private readonly IMongoUnitOfWork
        _unitOfWork = unitOfWork;

    public Task CreateAsync(Invoice invoice)
    {
        var session = _unitOfWork.Session;

        return session is not null

            ? _invoices.InsertOneAsync(session, invoice)

            : _invoices.InsertOneAsync(invoice);
    }

    public async Task<List<Invoice>> GetAllAsync(
        string companyId)
    {
        var filter = Builders<Invoice>.Filter
            .Eq(x => x.CompanyId, companyId);

        return await Find(filter)
            .SortByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<Invoice?> GetByIdAsync(
        string companyId,
        string invoiceId)
    {
        var filter = Builders<Invoice>.Filter
            .Where(x =>
                x.CompanyId == companyId &&
                x.Id == invoiceId);

        return await Find(filter)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Invoice>> GetByIdsAsync(
        string companyId,
        List<string> invoiceIds)
    {
        if (invoiceIds.Count == 0)
            return new List<Invoice>();

        var builder = Builders<Invoice>.Filter;

        var filter = builder.And(

            builder.Eq(x => x.CompanyId, companyId),

            builder.In(x => x.Id, invoiceIds));

        return await Find(filter)
            .ToListAsync();
    }


    public async Task<Invoice?> GetByPublicTokenAsync(
        string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var filter = Builders<Invoice>.Filter
            .Where(x =>
                x.PublicToken == token &&
                x.PublicLinkActive &&
                x.InvoiceStatus == InvoiceStatus.Issued);

        return await Find(filter)
            .FirstOrDefaultAsync();
    }

    public async Task<bool> UpdateAsync(
        Invoice invoice,
        int expectedVersion)
    {
        var filter = Builders<Invoice>.Filter
            .Where(x =>
                x.CompanyId == invoice.CompanyId &&
                x.Id == invoice.Id &&
                x.Version == expectedVersion);

        var now = DateTime.UtcNow;

        var update = Builders<Invoice>.Update

            .Set(x => x.CustomerId, invoice.CustomerId)

            .Set(x => x.CustomerName, invoice.CustomerName)

            .Set(x => x.BillingAddress,
                invoice.BillingAddress)

            .Set(x => x.CustomerGstNumber,
                invoice.CustomerGstNumber)

            .Set(x => x.PurchaseDate, invoice.PurchaseDate)

            .Set(x => x.DueDate, invoice.DueDate)

            .Set(x => x.Currency, invoice.Currency)

            .Set(x => x.Items, invoice.Items)

            .Set(x => x.SubTotal, invoice.SubTotal)

            .Set(x => x.TaxAmount, invoice.TaxAmount)

            .Set(x => x.TotalAmount, invoice.TotalAmount)

            .Set(x => x.InvoiceStatus, invoice.InvoiceStatus)
            .Set(x => x.PublicToken, invoice.PublicToken)
            .Set(x => x.PublicLinkActive,
                invoice.PublicLinkActive)

            .Set(x => x.Notes, invoice.Notes)

            .Set(x => x.UpdatedAt, now)

            .Inc(x => x.Version, 1);

        var session = _unitOfWork.Session;

        var result = session is not null

            ? await _invoices.UpdateOneAsync(
                session, filter, update)

            : await _invoices.UpdateOneAsync(
                filter, update);

        if (result.MatchedCount == 0)
            return false;

        invoice.Version = expectedVersion + 1;
        invoice.UpdatedAt = now;

        return true;
    }


    public async Task<bool> UpdatePaymentAsync(
        Invoice invoice,
        int expectedVersion)
    {
        var filter = Builders<Invoice>.Filter
            .Where(x =>
                x.CompanyId == invoice.CompanyId &&
                x.Id == invoice.Id &&
                x.Version == expectedVersion &&
                x.InvoiceStatus == InvoiceStatus.Issued);

        var now = DateTime.UtcNow;

        var update = Builders<Invoice>.Update

            .Set(x => x.Items, invoice.Items)

            .Set(x => x.PaidAmount, invoice.PaidAmount)

            .Set(x => x.PaymentStatus,invoice.PaymentStatus)
            .Set(x => x.InvoiceNumber, invoice.InvoiceNumber)
            .Set(x => x.IssuedAt, invoice.IssuedAt)
            .Set(x => x.UpdatedAt, now)

            .Inc(x => x.Version, 1);

        var result = await _invoices.UpdateOneAsync(
            _unitOfWork.RequireSession(),
            filter,
            update);

        if (result.MatchedCount == 0)
            return false;

        invoice.Version = expectedVersion + 1;
        invoice.UpdatedAt = now;

        return true;
    }


    private IFindFluent<Invoice, Invoice> Find(
        FilterDefinition<Invoice> filter)
    {
        var session = _unitOfWork.Session;

        return session is not null
            ? _invoices.Find(session, filter)
            : _invoices.Find(filter);
    }
}
