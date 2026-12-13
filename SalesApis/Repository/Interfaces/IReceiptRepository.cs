
using SalesApis.enums;

namespace SalesApis.Repository.Interfaces;

public interface IReceiptRepository
{
    Task CreateAsync(Receipt receipt);

    Task<Receipt?> GetByIdAsync(
        string companyId,
        string receiptId);

    Task<List<Receipt>> GetAllAsync(
        string companyId,
        string? customerId,
        ReceiptStatus? status,
        int page,
        int pageSize);

    Task<Receipt?> GetBySubmissionIdAsync(
        string companyId,
        string submissionId);

    Task<List<Receipt>> GetByInvoiceIdAsync(
        string companyId,
        string invoiceId);

    Task<bool> UpdateAsync(
        Receipt receipt,
        int expectedVersion);

    Task<bool> IssueAsync(
        string companyId,
        string receiptId,
        int expectedVersion);
}
