
using SalesApis.enums;

namespace SalesApis.Services.Interfaces;

public interface IPaymentSubmissionService
{
    Task<List<PaymentSubmissionResponseDto>> GetAllAsync(
        string companyId,
        PaymentSubmissionStatus? status,
        int page = 1,
        int pageSize = 20);

    Task<PaymentSubmissionResponseDto> GetByIdAsync(
        string companyId,
        string submissionId);

    Task<ReceiptResponseDto> ApproveAsync(
        string companyId,
        string submissionId,
        ApprovePaymentDto dto,
        string reviewedBy);

    Task<PaymentSubmissionResponseDto> RejectAsync(
        string companyId,
        string submissionId,
        RejectPaymentDto dto,
        string reviewedBy);
}
