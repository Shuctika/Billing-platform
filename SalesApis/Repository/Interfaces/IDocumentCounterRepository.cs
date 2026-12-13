
using SalesApis.enums;

namespace SalesApis.Repository.Interfaces;

public interface IDocumentCounterRepository
{
    Task<long> GetNextNumberAsync(
        string companyId,
        DocumentType documentType);

    Task<long> PeekNextNumberAsync(
        string companyId,
        DocumentType documentType);
}
