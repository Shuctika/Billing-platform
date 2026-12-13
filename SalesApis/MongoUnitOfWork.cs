
using MongoDB.Driver;
using SalesApis.Repository.Interfaces;

namespace SalesApis.Repository;

public class MongoUnitOfWork(MongoDbContext context)
    : IMongoUnitOfWork
{
    private readonly IMongoClient _client = context.Client;

    public IClientSessionHandle? Session
    {
        get;
        private set;
    }

    // ================= REQUIRE SESSION =================

    public IClientSessionHandle RequireSession()
    {
        if (Session is null || !Session.IsInTransaction)
        {
            throw new InvalidOperationException(
                "An active transaction is required.");
        }

        return Session;
    }

    // ================= EXECUTE TRANSACTION =================

    public async Task<T> ExecuteTransactionAsync<T>(
        Func<Task<T>> operation)
    {
        if (Session is not null)
        {
            throw new InvalidOperationException(
                "A transaction is already active.");
        }

        using var session =
            await _client.StartSessionAsync();

        Session = session;

        try
        {
            var options = new TransactionOptions(
                readConcern: ReadConcern.Snapshot,
                readPreference: ReadPreference.Primary,
                writeConcern: WriteConcern.WMajority);

            return await session.WithTransactionAsync(
                async (_, cancellationToken) =>
                {
                    return await operation();
                },
                options);
        }
        finally
        {
            Session = null;
        }
    }
}
