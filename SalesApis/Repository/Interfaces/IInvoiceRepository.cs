
namespace SalesApis.Repository.Interfaces;

public interface IInvoiceRepository
{
    Task CreateAsync(Invoice invoice);

    Task<List<Invoice>> GetAllAsync(
        string companyId);

    Task<Invoice?> GetByIdAsync(
        string companyId,
        string invoiceId);

    Task<bool> UpdateAsync(
        Invoice invoice,
        int expectedVersion);

    Task<List<Invoice>> GetByIdsAsync(
        string companyId,
        List<string> invoiceIds);

    Task<bool> UpdatePaymentAsync(
        Invoice invoice,
        int expectedVersion);

    Task<Invoice?> GetByPublicTokenAsync(
        string token);
}
