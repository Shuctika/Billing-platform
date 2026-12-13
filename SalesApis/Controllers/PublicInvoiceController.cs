using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SalesApis.Services.Interfaces;

namespace SalesApis.Controllers;

[ApiController]
[AllowAnonymous]
[Route("api/public/invoices")]
public class PublicInvoiceController(
    IPublicInvoiceService service)
    : ControllerBase
{
    private readonly IPublicInvoiceService
        _service = service;

    [HttpGet("{token}")]
    public async Task<ActionResult<PublicInvoiceDto>>
        GetInvoice(string token)
    {
        var invoice =
            await _service.GetInvoiceAsync(token);

        return Ok(invoice);
    }

    [HttpPost("{token}/payments")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    [RequestFormLimits(
        MultipartBodyLengthLimit = 6 * 1024 * 1024)]
    public async Task<
        ActionResult<PublicPaymentSubmissionResponseDto>>
        SubmitPayment(
            string token,
            [FromForm] SubmitPaymentDto dto)
    {
        var payment =
            await _service.SubmitPaymentAsync(
                token,
                dto);

        return StatusCode(
            StatusCodes.Status201Created,
            payment);
    }
}