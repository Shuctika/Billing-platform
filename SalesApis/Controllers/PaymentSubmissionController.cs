using Microsoft.AspNetCore.Mvc;
using SalesApis.enums;
using SalesApis.Services.Interfaces;
using System.Security.Claims;

namespace SalesApis.Controllers;

[ApiController]
[Route("api/companies/{companyId}/payment-submissions")]
public class PaymentSubmissionController(
    IPaymentSubmissionService service)
    : ControllerBase
{
    private readonly IPaymentSubmissionService
        _service = service;

    [HttpGet]
    public async Task<
        ActionResult<List<PaymentSubmissionResponseDto>>>
        GetAll(
            string companyId,
            [FromQuery] PaymentSubmissionStatus? status = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
    {
        var submissions =
            await _service.GetAllAsync(
                companyId,
                status,
                page,
                pageSize);

        return Ok(submissions);
    }


    [HttpGet("{submissionId}")]
    public async Task<
        ActionResult<PaymentSubmissionResponseDto>>
        GetById(
            string companyId,
            string submissionId)
    {
        var submission =
            await _service.GetByIdAsync(
                companyId,
                submissionId);

        return Ok(submission);
    }

    [HttpPatch("{submissionId}/approve")]
    public async Task<ActionResult<ReceiptResponseDto>>
        Approve(
            string companyId,
            string submissionId,
            [FromBody] ApprovePaymentDto dto)
    {
        var reviewedBy = GetReviewer();

        var receipt =
            await _service.ApproveAsync(
                companyId,
                submissionId,
                dto,
                reviewedBy);

        return Ok(receipt);
    }

    [HttpPatch("{submissionId}/reject")]
    public async Task<
        ActionResult<PaymentSubmissionResponseDto>>
        Reject(
            string companyId,
            string submissionId,
            [FromBody] RejectPaymentDto dto)
    {
        var reviewedBy = GetReviewer();

        var submission =
            await _service.RejectAsync(
                companyId,
                submissionId,
                dto,
                reviewedBy);

        return Ok(submission);
    }

    private string GetReviewer()
    {
        return User.FindFirstValue(
            ClaimTypes.NameIdentifier)

            ?? throw new UnauthorizedAccessException(
                "Authenticated reviewer is required.");
    }
}