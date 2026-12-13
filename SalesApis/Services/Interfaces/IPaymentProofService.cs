namespace SalesApis.Services.Interfaces;

public interface IPaymentProofService
{
    Task<string> SaveAsync(IFormFile file);

    Task DeleteAsync(string fileName);
}