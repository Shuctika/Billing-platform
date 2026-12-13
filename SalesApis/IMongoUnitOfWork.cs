using MongoDB.Driver;

namespace SalesApis.Repository.Interfaces;

public interface IMongoUnitOfWork
{
    IClientSessionHandle? Session { get; }
    IClientSessionHandle RequireSession();
    Task<T> ExecuteTransactionAsync<T>(
        Func<Task<T>> operation);
}