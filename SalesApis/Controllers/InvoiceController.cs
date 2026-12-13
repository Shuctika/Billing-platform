using Microsoft.AspNetCore.Mvc;

namespace SalesApis.Controllers;

[ApiController]
[Route("api/companies/{companyId}/invoices")]
public class InvoiceController(
    IInvoiceService service
) : ControllerBase
{
    private readonly IInvoiceService _service = service;
    // 1. GET NEXT INVOICE NUMBER

    [HttpGet("next-number")]
    public async Task<IActionResult> GetNextInvoiceNumber(
        string companyId)
    {
        var invoiceNumber =
            await _service.GetNextInvoiceNumberAsync(companyId);

        return Ok(new { invoiceNumber });
    }

    // 2. CREATE INVOICE

    [HttpPost]
    public async Task<IActionResult> CreateInvoice(
        string companyId,
        [FromBody] CreateInvoiceDto dto)
    {
        var invoice = await _service.CreateInvoiceAsync(
            companyId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                companyId,
                invoiceId = invoice.Id
            },
            invoice
        );
    }


    // 3. GET ALL INVOICES

    [HttpGet]
    public async Task<IActionResult> GetAll(
        string companyId)
    {
        var invoices = await _service.GetAllAsync(companyId);

        return Ok(invoices);
    }


    // 4. GET INVOICE BY ID

    [HttpGet("{invoiceId}")]
    public async Task<IActionResult> GetById(
        string companyId,
        string invoiceId)
    {
        var invoice = await _service.GetByIdAsync(
            companyId, invoiceId);

        if (invoice == null)
            return NotFound();

        return Ok(invoice);
    }


    // 5. UPDATE INVOICE INFORMATION

    [HttpPut("{invoiceId}")]
    public async Task<IActionResult> UpdateInvoice(
        string companyId,
        string invoiceId,
        [FromBody] UpdateInvoiceDto dto)
    {
        var invoice = await _service.UpdateAsync(
            companyId, invoiceId, dto);

        return Ok(invoice);
    }


    // 6. ADD INVOICE ITEM

    [HttpPost("{invoiceId}/items")]
    public async Task<IActionResult> AddItem(
        string companyId,
        string invoiceId,
        [FromBody] AddInvoiceItemDto dto)
    {
        var invoice = await _service.AddItemAsync(
            companyId, invoiceId, dto);

        return Ok(invoice);
    }


    // 7. UPDATE INVOICE ITEM

    [HttpPut("{invoiceId}/items/{itemId}")]
    public async Task<IActionResult> UpdateItem(
        string companyId,
        string invoiceId,
        string itemId,
        [FromBody] UpdateInvoiceItemDto dto)
    {
        var invoice = await _service.UpdateItemAsync(
            companyId, invoiceId, itemId, dto);

        return Ok(invoice);
    }


    // 8. REMOVE INVOICE ITEM

    [HttpDelete("{invoiceId}/items/{itemId}")]
    public async Task<IActionResult> RemoveItem(
        string companyId,
        string invoiceId,
        string itemId,
        [FromQuery] int version)
    {
        var invoice = await _service.RemoveItemAsync(
            companyId, invoiceId, itemId, version);

        return Ok(invoice);
    }

    // 9. REORDER INVOICE ITEMS

    [HttpPut("{invoiceId}/items/reorder")]
    public async Task<IActionResult> ReorderItems(
        string companyId,
        string invoiceId,
        [FromBody] ReorderInvoiceItemsDto dto)
    {
        var invoice = await _service.ReorderItemsAsync(
            companyId, invoiceId, dto);

        return Ok(invoice);
    }

    // 10. ISSUE INVOICE

    [HttpPatch("{invoiceId}/issue")]
    public async Task<IActionResult> IssueInvoice(
        string companyId,
        string invoiceId,
        [FromQuery] int version)
    {
        var invoice = await _service.IssueAsync(
            companyId, invoiceId, version);

        return Ok(invoice);
    }

    // 11. CANCEL INVOICE

    [HttpPatch("{invoiceId}/cancel")]
    public async Task<IActionResult> CancelInvoice(
        string companyId,
        string invoiceId,
        [FromQuery] int version)
    {
        var invoice = await _service.CancelAsync(
            companyId, invoiceId, version);

        return Ok(invoice);
    }
}