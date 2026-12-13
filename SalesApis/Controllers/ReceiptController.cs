using Microsoft.AspNetCore.Mvc;
using SalesApis.enums;
using SalesApis.Services.Interfaces;

namespace SalesApis.Controllers;

[ApiController]
[Route("api/companies/{companyId}/receipts")]
public class ReceiptController(
    IReceiptService service)
    : ControllerBase
{
    private readonly IReceiptService
        _service = service;


    [HttpGet]
    public async Task<
        ActionResult<List<ReceiptResponseDto>>>
        GetAll(
            string companyId,
            [FromQuery] string? customerId = null,
            [FromQuery] ReceiptStatus? status = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
    {
        var receipts =
            await _service.GetAllAsync(
                companyId,
                customerId,
                status,
                page,
                pageSize);

        return Ok(receipts);
    }


    [HttpGet("{receiptId}")]
    public async Task<ActionResult<ReceiptResponseDto>>
        GetById(
            string companyId,
            string receiptId)
    {
        var receipt =
            await _service.GetByIdAsync(
                companyId,
                receiptId);

        return Ok(receipt);
    }


    [HttpPut("{receiptId}")]
    public async Task<ActionResult<ReceiptResponseDto>>
        Update(
            string companyId,
            string receiptId,
            [FromBody] UpdateReceiptDto dto)
    {
        var receipt =
            await _service.UpdateAsync(
                companyId,
                receiptId,
                dto);

        return Ok(receipt);
    }


    [HttpPatch("{receiptId}/issue")]
    public async Task<ActionResult<ReceiptResponseDto>>
        Issue(
            string companyId,
            string receiptId,
            [FromQuery] int version)
    {
        var receipt =
            await _service.IssueAsync(
                companyId,
                receiptId,
                version);

        return Ok(receipt);
    }
}