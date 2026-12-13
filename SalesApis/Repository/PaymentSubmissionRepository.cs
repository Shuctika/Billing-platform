
using MongoDB.Driver;
using SalesApis.enums;
using SalesApis.Repository.Interfaces;

namespace SalesApis.Repository;

public class PaymentSubmissionRepository(
    MongoDbContext context,
    IMongoUnitOfWork unitOfWork)
    : IPaymentSubmissionRepository
{
    private readonly IMongoCollection<PaymentSubmission>
        _submissions = context.PaymentSubmissions;

    private readonly IMongoUnitOfWork
        _unitOfWork = unitOfWork;

    // ================= CREATE =================

    public Task CreateAsync(PaymentSubmission submission)
    {
        var session = _unitOfWork.Session;

        return session is not null

            ? _submissions.InsertOneAsync(
                session, submission)

            : _submissions.InsertOneAsync(submission);
    }

    // ================= GET BY ID =================

    public async Task<PaymentSubmission?> GetByIdAsync(
        string companyId,
        string submissionId)
    {
        var filter = Builders<PaymentSubmission>.Filter
            .Where(x =>
                x.CompanyId == companyId &&
                x.Id == submissionId);

        return await Find(filter)
            .FirstOrDefaultAsync();
    }

    // ================= GET ALL =================

    public async Task<List<PaymentSubmission>> GetAllAsync(
        string companyId,
        PaymentSubmissionStatus? status,
        int page,
        int pageSize)
    {
        var builder = Builders<PaymentSubmission>.Filter;

        var filter = builder.Eq(
            x => x.CompanyId, companyId);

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

    // ================= GET BY INVOICE =================

    public async Task<List<PaymentSubmission>>
        GetByInvoiceIdAsync(
            string companyId,
            string invoiceId)
    {
        var filter = Builders<PaymentSubmission>.Filter
            .Where(x =>
                x.CompanyId == companyId &&
                x.InvoiceId == invoiceId);

        return await Find(filter)
            .SortByDescending(x => x.CreatedAt)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }

    // ================= DUPLICATE REFERENCE =================

    public async Task<bool> ExistsByReferenceAsync(
        string companyId,
        string referenceNumber)
    {
        if (string.IsNullOrWhiteSpace(referenceNumber))
            return false;

        var builder = Builders<PaymentSubmission>.Filter;

        var filter = builder.And(

            builder.Eq(
                x => x.CompanyId, companyId),

            builder.Eq(
                x => x.ReferenceNumber, referenceNumber),

            builder.In(
                x => x.Status,
                new[]
                {
                    PaymentSubmissionStatus.Submitted,
                    PaymentSubmissionStatus.Approved
                })
        );

        return await Find(filter).AnyAsync();
    }

    // ================= APPROVE =================

    public async Task<bool> ApproveAsync(
        string companyId,
        string submissionId,
        string receiptId,
        string reviewedBy)
    {
        var filter = Builders<PaymentSubmission>.Filter
            .Where(x =>
                x.CompanyId == companyId &&
                x.Id == submissionId &&
                x.Status == PaymentSubmissionStatus.Submitted);

        var now = DateTime.UtcNow;

        var update = Builders<PaymentSubmission>.Update

            .Set(x => x.Status,
                PaymentSubmissionStatus.Approved)

            .Set(x => x.ReceiptId, receiptId)

            .Set(x => x.ReviewedBy, reviewedBy)

            .Set(x => x.ReviewedAt, now)

            .Set(x => x.UpdatedAt, now);

        var result = await _submissions.UpdateOneAsync(
            _unitOfWork.RequireSession(),
            filter,
            update);

        return result.MatchedCount > 0;
    }

    // ================= REJECT =================

    public async Task<bool> RejectAsync(
        string companyId,
        string submissionId,
        string reason,
        string reviewedBy)
    {
        var filter = Builders<PaymentSubmission>.Filter
            .Where(x =>
                x.CompanyId == companyId &&
                x.Id == submissionId &&
                x.Status == PaymentSubmissionStatus.Submitted);

        var now = DateTime.UtcNow;

        var update = Builders<PaymentSubmission>.Update

            .Set(x => x.Status,
                PaymentSubmissionStatus.Rejected)
            .Set(x => x.RejectReason, reason)
            .Set(x => x.ReviewedBy, reviewedBy)
            .Set(x => x.ReviewedAt, now)
            .Set(x => x.UpdatedAt, now);
        var session = _unitOfWork.Session;

        var result = session is not null ? await _submissions.UpdateOneAsync(
                session, filter, update): await _submissions.UpdateOneAsync(filter, update);
        return result.MatchedCount > 0;
    }


    private IFindFluent<PaymentSubmission, PaymentSubmission>
        Find(FilterDefinition<PaymentSubmission> filter)
    {
        var session = _unitOfWork.Session;
        return session is not null? _submissions.Find(session, filter): _submissions.Find(filter);
    }
}
