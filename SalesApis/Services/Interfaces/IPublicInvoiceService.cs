namespace SalesApis.Services.Interfaces;

public interface IPublicInvoiceService
{
    Task<PublicInvoiceDto> GetInvoiceAsync(
        string token);

    Task<PublicPaymentSubmissionResponseDto> SubmitPaymentAsync(
        string token,
        SubmitPaymentDto dto);
}