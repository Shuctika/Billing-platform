
using Microsoft.AspNetCore.Mvc;
using SalesApis.Services.Interfaces;

namespace SalesApis.Controllers;

[ApiController]
[Route("api/companies/{companyId}/products")]
public class ProductController(
    IProductService service
) : ControllerBase
{
    private readonly IProductService _service = service;

    // 1. CREATE PRODUCT
    [HttpPost]
    public async Task<IActionResult> Create(
        string companyId,
        [FromBody] CreateProductDto dto)
    {
        var product = await _service.CreateAsync(
            companyId,
            dto);

        return Ok(product);
    }

    // 2. GET ALL PRODUCTS
    [HttpGet]
    public async Task<IActionResult> GetAll(string companyId)
    {
        var products = await _service.GetAllAsync(companyId);

        return Ok(products);
    }

    // 3. GET PRODUCT BY ID
    [HttpGet("{productId}")]
    public async Task<IActionResult> GetById(
        string companyId,
        string productId)
    {
        var product = await _service.GetByIdAsync(
            companyId,
            productId);

        if (product is null)
            return NotFound();

        return Ok(product);
    }

    // 4. UPDATE PRODUCT
    [HttpPut("{productId}")]
    public async Task<IActionResult> Update(
        string companyId,
        string productId,
        [FromBody] UpdateProductDto dto)
    {
        var product = await _service.UpdateAsync(
            companyId,
            productId,
            dto);

        return Ok(product);
    }

    // 5. DEACTIVATE PRODUCT
    [HttpPatch("{productId}/deactivate")]
    public async Task<IActionResult> Deactivate(
        string companyId,
        string productId)
    {
        var isDeactivated = await _service.DeactivateAsync(
            companyId,
            productId);

        if (!isDeactivated)
            return NotFound();

        return NoContent();
    }
}
