using SalesApis.enums;

namespace SalesApis.Services.Interfaces;

public interface IReceiptService
{
    Task<List<ReceiptResponseDto>> GetAllAsync(
        string companyId,
        string? customerId,
        ReceiptStatus? status,
        int page = 1,
        int pageSize = 20);

    Task<ReceiptResponseDto> GetByIdAsync(
        string companyId,
        string receiptId);

    Task<ReceiptResponseDto> UpdateAsync(
        string companyId,
        string receiptId,
        UpdateReceiptDto dto);

    Task<ReceiptResponseDto> IssueAsync(
        string companyId,
        string receiptId,
        int version);

    Task<ReceiptResponseDto> CancelAsync(
        string companyId,
        string receiptId,
        int version);
}