using MongoDB.Bson;
using SalesApis.enums;
using SalesApis.Repository.Interfaces;
using SalesApis.Services.Interfaces;
using SalesApis.Services.Helpers;

namespace SalesApis.Services;

public class PaymentSubmissionService(
    IPaymentSubmissionRepository paymentRepository,
    IInvoiceRepository invoiceRepository,
    IReceiptRepository receiptRepository,
    ICustomerRepository customerRepository,
    IDocumentCounterRepository counterRepository,
    IMongoUnitOfWork unitOfWork)
    : IPaymentSubmissionService
{
    private readonly IPaymentSubmissionRepository
        _paymentRepository = paymentRepository;

    private readonly IInvoiceRepository
        _invoiceRepository = invoiceRepository;

    private readonly IReceiptRepository
        _receiptRepository = receiptRepository;

    private readonly ICustomerRepository
        _customerRepository = customerRepository;

    private readonly IDocumentCounterRepository
        _counterRepository = counterRepository;

    private readonly IMongoUnitOfWork
        _unitOfWork = unitOfWork;

    // ================= GET ALL =================

    public async Task<List<PaymentSubmissionResponseDto>>
        GetAllAsync(
            string companyId,
            PaymentSubmissionStatus? status,
            int page = 1,
            int pageSize = 20)
    {
        companyId =
            PaymentAllocationHelper.NormalizeId(companyId);

        if (page < 1 || page > 10000)
        {
            throw new ArgumentException(
                "Invalid page number.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            throw new ArgumentException(
                "Page size must be between 1 and 100.");
        }

        if (status.HasValue &&
            !Enum.IsDefined(status.Value))
        {
            throw new ArgumentException(
                "Invalid payment submission status.");
        }

        var submissions =
            await _paymentRepository.GetAllAsync(
                companyId,
                status,
                page,
                pageSize);

        return submissions
            .Select(MapToDto)
            .ToList();
    }

    // ================= GET BY ID =================

    public async Task<PaymentSubmissionResponseDto>
        GetByIdAsync(
            string companyId,
            string submissionId)
    {
        companyId =
            PaymentAllocationHelper.NormalizeId(companyId);

        submissionId =
            PaymentAllocationHelper.NormalizeId(submissionId);

        var submission = await GetSubmissionAsync(
            companyId,
            submissionId);

        return MapToDto(submission);
    }

    // ================= APPROVE PAYMENT =================

    public async Task<ReceiptResponseDto> ApproveAsync(
        string companyId,
        string submissionId,
        ApprovePaymentDto dto,
        string reviewedBy)
    {
        companyId =
            PaymentAllocationHelper.NormalizeId(companyId);

        submissionId =
            PaymentAllocationHelper.NormalizeId(submissionId);

        ValidateReviewer(reviewedBy);

        ArgumentNullException.ThrowIfNull(dto);

        if (dto.Notes?.Length > 1000)
        {
            throw new ArgumentException(
                "Notes cannot exceed 1000 characters.");
        }

        return await _unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                // 1. Retrieve payment submission.

                var submission = await GetSubmissionAsync(
                    companyId,
                    submissionId);

                // 2. Prevent duplicate approval.

                if (submission.Status ==
                    PaymentSubmissionStatus.Approved)
                {
                    return await GetExistingReceiptAsync(
                        submission);
                }

                if (submission.Status !=
                    PaymentSubmissionStatus.Submitted)
                {
                    throw new InvalidOperationException(
                        "Only submitted payments can be approved.");
                }

                // 3. Validate received amount and allocations.

                decimal receivedAmount = submission.Amount;

                PaymentAllocationHelper.ValidateAllocations(
                    dto.Allocations,
                    receivedAmount);

                // 4. Retrieve customer.

                var customer =
                    await _customerRepository.GetByIdAsync(
                        companyId,
                        submission.CustomerId);

                if (customer is null)
                {
                    throw new KeyNotFoundException(
                        "Customer not found.");
                }

                // 5. Retrieve all affected invoices.

                var invoiceIds = dto.Allocations
                    .Select(x =>
                        PaymentAllocationHelper.NormalizeId(
                            x.InvoiceId))
                    .Distinct()
                    .ToList();

                var invoices = invoiceIds.Count == 0

                    ? new List<Invoice>()

                    : await _invoiceRepository.GetByIdsAsync(
                        companyId,
                        invoiceIds);

                if (invoices.Count != invoiceIds.Count)
                {
                    throw new KeyNotFoundException(
                        "One or more invoices were not found.");
                }

                // 6. Validate invoices.

                foreach (var invoice in invoices)
                {
                    PaymentAllocationHelper.ValidateInvoice(
                        invoice,
                        companyId,
                        submission.CustomerId,
                        submission.Currency);
                }

                var invoiceMap = invoices.ToDictionary(
                    x => PaymentAllocationHelper.NormalizeId(x.Id));

                // 7. Apply payments to invoice items.

                var resolvedAllocations =
                    PaymentAllocationHelper.ApplyAllocations(
                        dto.Allocations,
                        invoiceMap);

                // 8. Calculate allocated and unallocated amounts.

                decimal allocatedAmount =
                    resolvedAllocations.Sum(x => x.Amount);

                decimal unallocatedAmount =
                    receivedAmount - allocatedAmount;

                if (unallocatedAmount < 0)
                {
                    throw new InvalidOperationException(
                        "Allocated amount exceeds payment.");
                }

                // 9. Save invoice payment balances.

                foreach (var invoice in invoices)
                {
                    int expectedVersion = invoice.Version;

                    invoice.RecalculatePayment();

                    bool updated =
                        await _invoiceRepository.UpdatePaymentAsync(
                            invoice,
                            expectedVersion);

                    if (!updated)
                    {
                        throw new InvalidOperationException(
                            $"Invoice {invoice.InvoiceNumber} " +
                            "was modified. Retry the operation.");
                    }
                }

                // 10. Add unallocated amount as customer credit.

                if (unallocatedAmount > 0)
                {
                    bool creditUpdated =
                        await _customerRepository.AddCreditAsync(
                            companyId,
                            submission.CustomerId,
                            submission.Currency,
                            unallocatedAmount);

                    if (!creditUpdated)
                    {
                        throw new InvalidOperationException(
                            "Unable to update customer credit.");
                    }
                }

                // 11. Generate receipt number.

                long receiptNumber =
                    await _counterRepository.GetNextNumberAsync(
                        companyId,
                        DocumentType.Receipt);

                // 12. Create draft receipt.

                var receipt = new Receipt
                {
                    Id = ObjectId.GenerateNewId().ToString(),

                    CompanyId = companyId,

                    ReceiptNumber =
                        $"REC-{receiptNumber:D5}",

                    PaymentSubmissionId = submission.Id,

                    CustomerId = submission.CustomerId,

                    CustomerName = customer.Name,

                    ReceiptDate = submission.PaidOn,

                    Currency = submission.Currency,

                    ReceivedAmount = receivedAmount,

                    PaymentMethod = submission.Method,

                    TransactionReference =
                        submission.ReferenceNumber,

                    Allocations = resolvedAllocations,

                    Status = ReceiptStatus.Draft,

                    Notes = Normalize(dto.Notes),

                    Version = 1,

                    CreatedAt = DateTime.UtcNow
                };

                await _receiptRepository.CreateAsync(receipt);

                // 13. Mark payment submission as approved.

                bool approved =
                    await _paymentRepository.ApproveAsync(
                        companyId,
                        submissionId,
                        receipt.Id,
                        reviewedBy);

                if (!approved)
                {
                    throw new InvalidOperationException(
                        "Payment has already been processed.");
                }

                return MapReceiptToDto(receipt);
            });
    }

    // ================= REJECT PAYMENT =================

    public async Task<PaymentSubmissionResponseDto>
        RejectAsync(
            string companyId,
            string submissionId,
            RejectPaymentDto dto,
            string reviewedBy)
    {
        companyId =
            PaymentAllocationHelper.NormalizeId(companyId);

        submissionId =
            PaymentAllocationHelper.NormalizeId(submissionId);

        ValidateReviewer(reviewedBy);

        ArgumentNullException.ThrowIfNull(dto);

        var reason = Normalize(dto.Reason);

        if (reason is null ||
            reason.Length < 3 ||
            reason.Length > 500)
        {
            throw new ArgumentException(
                "Rejection reason must contain " +
                "between 3 and 500 characters.");
        }

        bool rejected =
            await _paymentRepository.RejectAsync(
                companyId,
                submissionId,
                reason,
                reviewedBy);

        var submission = await GetSubmissionAsync(
            companyId,
            submissionId);

        if (!rejected)
        {
            throw new InvalidOperationException(
                "Only submitted payments can be rejected.");
        }

        return MapToDto(submission);
    }

    // ================= GET SUBMISSION HELPER =================

    private async Task<PaymentSubmission> GetSubmissionAsync(
        string companyId,
        string submissionId)
    {
        var submission =
            await _paymentRepository.GetByIdAsync(
                companyId,
                submissionId);

        return submission ??
            throw new KeyNotFoundException(
                "Payment submission not found.");
    }

    // ================= EXISTING RECEIPT HELPER =================

    private async Task<ReceiptResponseDto>
        GetExistingReceiptAsync(
            PaymentSubmission submission)
    {
        if (string.IsNullOrWhiteSpace(submission.ReceiptId))
        {
            throw new InvalidOperationException(
                "Approved payment has no receipt.");
        }

        var receipt =
            await _receiptRepository.GetByIdAsync(
                submission.CompanyId,
                submission.ReceiptId);

        if (receipt is null)
        {
            throw new InvalidOperationException(
                "Existing receipt not found.");
        }

        return MapReceiptToDto(receipt);
    }

    private static void ValidateReviewer(string reviewedBy)
    {
        if (string.IsNullOrWhiteSpace(reviewedBy))
        {
            throw new ArgumentException(
                "Reviewer is required.");
        }
    }

    // ================= NORMALIZE STRING =================

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    // ================= MAP PAYMENT SUBMISSION =================

    private static PaymentSubmissionResponseDto MapToDto(
        PaymentSubmission submission)
    {
        return new PaymentSubmissionResponseDto
        {
            Id = submission.Id,
            CompanyId = submission.CompanyId,

            InvoiceId = submission.InvoiceId,
            InvoiceNumber = submission.InvoiceNumber,

            CustomerId = submission.CustomerId,
            Currency = submission.Currency,

            Amount = submission.Amount,
            PaidOn = submission.PaidOn,

            Method = submission.Method.ToString(),

            ReferenceNumber = submission.ReferenceNumber,

            PayerName = submission.PayerName,
            PayerEmail = submission.PayerEmail,
            PayerPhone = submission.PayerPhone,

            Remarks = submission.Remarks,

            HasProof = !string.IsNullOrWhiteSpace(
                submission.ProofFileName),

            SuggestedAllocations =
                submission.SuggestedAllocations,

            Status = submission.Status.ToString(),

            RejectReason = submission.RejectReason,

            ReviewedBy = submission.ReviewedBy,
            ReviewedAt = submission.ReviewedAt,

            ReceiptId = submission.ReceiptId,

            CreatedAt = submission.CreatedAt
        };
    }

    // ================= MAP RECEIPT =================

    private static ReceiptResponseDto MapReceiptToDto(
        Receipt receipt)
    {
        return new ReceiptResponseDto
        {
            Id = receipt.Id,
            CompanyId = receipt.CompanyId,

            ReceiptNumber = receipt.ReceiptNumber,

            PaymentSubmissionId =
                receipt.PaymentSubmissionId,

            CustomerId = receipt.CustomerId,
            CustomerName = receipt.CustomerName,

            ReceiptDate = receipt.ReceiptDate,
            Currency = receipt.Currency,

            ReceivedAmount = receipt.ReceivedAmount,
            AllocatedAmount = receipt.AllocatedAmount,
            UnallocatedAmount = receipt.UnallocatedAmount,

            PaymentMethod =
                receipt.PaymentMethod.ToString(),

            TransactionReference =
                receipt.TransactionReference,

            Allocations = receipt.Allocations,

            ReceiptStatus = receipt.Status.ToString(),

            Notes = receipt.Notes,
            Version = receipt.Version,

            CreatedAt = receipt.CreatedAt,
            UpdatedAt = receipt.UpdatedAt
        };
    }
}