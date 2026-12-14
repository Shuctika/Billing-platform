namespace SalesApis.Services.Interfaces;

public interface IProductService
{
    Task<ProductResponseDto> CreateAsync(
        string companyId,
        CreateProductDto dto);

    Task<List<ProductResponseDto>> GetAllAsync(
        string companyId);

    Task<ProductResponseDto?> GetByIdAsync(
        string companyId,
        string productId);

    Task<ProductResponseDto> UpdateAsync(
        string companyId,
        string productId,
        UpdateProductDto dto);

    Task<bool> DeactivateAsync(
        string companyId,
        string productId);
}