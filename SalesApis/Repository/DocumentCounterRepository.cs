
using MongoDB.Driver;
using SalesApis.enums;
using SalesApis.Repository.Interfaces;

namespace SalesApis.Repository;

public class DocumentCounterRepository(
    MongoDbContext context,
    IMongoUnitOfWork unitOfWork)
    : IDocumentCounterRepository
{
    private readonly IMongoCollection<DocumentCounter>
        _counters = context.DocumentCounters;

    private readonly IMongoUnitOfWork
        _unitOfWork = unitOfWork;

    public async Task<long> GetNextNumberAsync(
        string companyId,
        DocumentType documentType)
    {
        var filter = Builders<DocumentCounter>.Filter
            .Where(x =>
                x.CompanyId == companyId &&
                x.DocumentType == documentType);

        var now = DateTime.UtcNow;

        var update = Builders<DocumentCounter>.Update

            .Inc(x => x.LastNumber, 1L)

            .SetOnInsert(
                x => x.CompanyId, companyId)

            .SetOnInsert(
                x => x.DocumentType, documentType)

            .SetOnInsert(
                x => x.CreatedAt, now)

            .Set(x => x.UpdatedAt, now);

        var options =
            new FindOneAndUpdateOptions<DocumentCounter>
            {
                IsUpsert = true,

                ReturnDocument = ReturnDocument.After
            };

        var session = _unitOfWork.Session;

        if (documentType == DocumentType.Receipt)
        {
            session = _unitOfWork.RequireSession();
        }

        var counter = session is not null

            ? await _counters.FindOneAndUpdateAsync(
                session,
                filter,
                update,
                options)

            : await _counters.FindOneAndUpdateAsync(
                filter,
                update,
                options);

        return counter.LastNumber;
    }


    public async Task<long> PeekNextNumberAsync(
        string companyId,
        DocumentType documentType)
    {
        var filter = Builders<DocumentCounter>.Filter
            .Where(x =>
                x.CompanyId == companyId &&
                x.DocumentType == documentType);

        var session = _unitOfWork.Session;

        var query = session is not null

            ? _counters.Find(session, filter)
            : _counters.Find(filter);

        var lastNumber = await query

            .Project(x => x.LastNumber)

            .FirstOrDefaultAsync();

        return lastNumber + 1;
    }
}
