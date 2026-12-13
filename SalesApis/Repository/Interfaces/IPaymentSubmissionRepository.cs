
using SalesApis.enums;

namespace SalesApis.Repository.Interfaces;

public interface IPaymentSubmissionRepository
{
    Task CreateAsync(PaymentSubmission submission);

    Task<PaymentSubmission?> GetByIdAsync(
        string companyId,
        string submissionId);

    Task<List<PaymentSubmission>> GetAllAsync(
        string companyId,
        PaymentSubmissionStatus? status,
        int page,
        int pageSize);

    Task<List<PaymentSubmission>> GetByInvoiceIdAsync(
        string companyId,
        string invoiceId);

    Task<bool> ExistsByReferenceAsync(
        string companyId,
        string referenceNumber);

    Task<bool> ApproveAsync(
        string companyId,
        string submissionId,
        string receiptId,
        string reviewedBy);

    Task<bool> RejectAsync(
        string companyId,
        string submissionId,
        string reason,
        string reviewedBy);
}
