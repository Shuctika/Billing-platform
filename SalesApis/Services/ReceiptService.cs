using MongoDB.Bson;
using SalesApis.enums;
using SalesApis.Repository.Interfaces;
using SalesApis.Services.Interfaces;
using SalesApis.Services.Helpers;

namespace SalesApis.Services;

public class ReceiptService(
    IReceiptRepository receiptRepository,
    IInvoiceRepository invoiceRepository,
    ICustomerRepository customerRepository,
    IMongoUnitOfWork unitOfWork)
    : IReceiptService
{
    private readonly IReceiptRepository
        _receiptRepository = receiptRepository;

    private readonly IInvoiceRepository
        _invoiceRepository = invoiceRepository;

    private readonly ICustomerRepository
        _customerRepository = customerRepository;

    private readonly IMongoUnitOfWork
        _unitOfWork = unitOfWork;

    public async Task<List<ReceiptResponseDto>> GetAllAsync(
        string companyId,
        string? customerId = null,
        ReceiptStatus? status = null,
        int page = 1,
        int pageSize = 20)
    {
        companyId = ValidateId(companyId);

        if (customerId != null)
            customerId = ValidateId(customerId);

        if (page < 1 || page > 10000)
            throw new ArgumentException("Invalid page.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException("Invalid page size.");

        if (status.HasValue &&
            !Enum.IsDefined(status.Value))
        {
            throw new ArgumentException(
                "Invalid receipt status.");
        }

        var receipts = await _receiptRepository.GetAllAsync(
            companyId,
            customerId,
            status,
            page,
            pageSize);

        return receipts.Select(MapToDto).ToList();
    }

    public async Task<ReceiptResponseDto> GetByIdAsync(
        string companyId,
        string receiptId)
    {
        companyId = ValidateId(companyId);
        receiptId = ValidateId(receiptId);

        var receipt = await GetReceiptAsync(
            companyId,
            receiptId);

        return MapToDto(receipt);
    }

    public async Task<ReceiptResponseDto> UpdateAsync(
        string companyId,
        string receiptId,
        UpdateReceiptDto dto)
    {
        companyId = ValidateId(companyId);
        receiptId = ValidateId(receiptId);
        ArgumentNullException.ThrowIfNull(dto);
        ValidateVersion(dto.Version);

        if (dto.Notes?.Length > 1000)
        {
            throw new ArgumentException(
                "Notes cannot exceed 1000 characters.");
        }

        return await _unitOfWork.ExecuteTransactionAsync(
            async () =>
            {
                var receipt = await GetReceiptAsync(
                    companyId,
                    receiptId);

                ValidateEditableReceipt(
                    receipt,
                    dto.Version);

                PaymentAllocationHelper.ValidateAllocations(
                    receipt.Allocations,
                    receipt.ReceivedAmount);

                PaymentAllocationHelper.ValidateAllocations(
                    dto.Allocations,
                    receipt.ReceivedAmount);

                decimal oldCredit =
                    receipt.UnallocatedAmount;

                // Get both old and new invoice IDs.

                var invoiceIds = receipt.Allocations
                    .Concat(dto.Allocations)
                    .Select(x =>
                        PaymentAllocationHelper.NormalizeId(
                            x.InvoiceId))
                    .Distinct()
                    .ToList();

                var invoices =
                    await _invoiceRepository.GetByIdsAsync(
                        companyId,
                        invoiceIds);

                if (invoices.Count != invoiceIds.Count)
                {
                    throw new KeyNotFoundException(
                        "One or more invoices were not found.");
                }

                var invoiceMap = invoices.ToDictionary(
                    x => PaymentAllocationHelper.NormalizeId(x.Id));

                foreach (var invoice in invoices)
                {
                    PaymentAllocationHelper.ValidateInvoice(
                        invoice,
                        companyId,
                        receipt.CustomerId,
                        receipt.Currency);
                }

                // Reverse previous allocations in memory.

                PaymentAllocationHelper.ReverseAllocations(
                    receipt.Allocations,
                    invoiceMap);

                // Apply new allocations in memory.

                var resolvedAllocations =
                    PaymentAllocationHelper.ApplyAllocations(
                        dto.Allocations,
                        invoiceMap);

                decimal newCredit =
                    receipt.ReceivedAmount -
                    resolvedAllocations.Sum(x => x.Amount);

                // Adjust customer advance balance.

                await AdjustCustomerCreditAsync(
                    receipt,
                    oldCredit,
                    newCredit);

                // Save affected invoices.

                foreach (var invoice in invoices)
                {
                    int expectedVersion = invoice.Version;

                    invoice.RecalculatePayment();

                    bool updated =
                        await _invoiceRepository
                            .UpdatePaymentAsync(
                                invoice,
                                expectedVersion);

                    if (!updated)
                    {
                        throw new InvalidOperationException(
                            "Invoice was modified concurrently.");
                    }
                }

                // Save receipt.

                receipt.Allocations = resolvedAllocations;

                receipt.Notes =
                    string.IsNullOrWhiteSpace(dto.Notes)
                        ? null
                        : dto.Notes.Trim();

                bool receiptUpdated =
                    await _receiptRepository.UpdateAsync(
                        receipt,
                        dto.Version);

                if (!receiptUpdated)
                {
                    throw new InvalidOperationException(
                        "Receipt was modified concurrently.");
                }

                return MapToDto(receipt);
            });
    }

    // ================= ISSUE RECEIPT =================

    public async Task<ReceiptResponseDto> IssueAsync(
        string companyId,
        string receiptId,
        int version)
    {
        companyId = ValidateId(companyId);
        receiptId = ValidateId(receiptId);

        ValidateVersion(version);

        var receipt = await GetReceiptAsync(
            companyId,
            receiptId);

        ValidateEditableReceipt(receipt, version);

        bool issued = await _receiptRepository.IssueAsync(
            companyId,
            receiptId,
            version);

        if (!issued)
        {
            throw new InvalidOperationException(
                "Receipt was modified concurrently.");
        }

        var updatedReceipt = await GetReceiptAsync(
            companyId,
            receiptId);

        return MapToDto(updatedReceipt);
    }

    // ================= CANCEL RECEIPT =================

    public Task<ReceiptResponseDto> CancelAsync(
        string companyId,
        string receiptId,
        int version)
    {
        throw new NotSupportedException(
            "Receipt cancellation is not enabled yet.");
    }

    // ================= CUSTOMER CREDIT =================

    private async Task AdjustCustomerCreditAsync(
        Receipt receipt,
        decimal oldCredit,
        decimal newCredit)
    {
        decimal difference = newCredit - oldCredit;

        if (difference == 0)
            return;

        if (difference > 0)
        {
            bool added =
                await _customerRepository.AddCreditAsync(
                    receipt.CompanyId,
                    receipt.CustomerId,
                    receipt.Currency,
                    difference);

            if (!added)
            {
                throw new InvalidOperationException(
                    "Unable to add customer credit.");
            }
        }
        else
        {
            bool deducted =
                await _customerRepository.DeductCreditAsync(
                    receipt.CompanyId,
                    receipt.CustomerId,
                    receipt.Currency,
                    Math.Abs(difference));

            if (!deducted)
            {
                throw new InvalidOperationException(
                    "Insufficient customer advance balance.");
            }
        }
    }

    // ================= GET RECEIPT HELPER =================

    private async Task<Receipt> GetReceiptAsync(
        string companyId,
        string receiptId)
    {
        var receipt = await _receiptRepository.GetByIdAsync(
            companyId,
            receiptId);

        return receipt ?? throw new KeyNotFoundException(
            "Receipt not found.");
    }

    // ================= VALIDATE EDITABLE RECEIPT =================

    private static void ValidateEditableReceipt(
        Receipt receipt,
        int expectedVersion)
    {
        if (receipt.Version != expectedVersion)
        {
            throw new InvalidOperationException(
                "Receipt has changed. Retrieve the latest receipt.");
        }

        if (receipt.Status != ReceiptStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft receipts can be modified.");
        }
    }

    // ================= VALIDATE VERSION =================

    private static void ValidateVersion(int version)
    {
        if (version < 1)
        {
            throw new ArgumentException(
                "Invalid version.");
        }
    }

    // ================= VALIDATE ID =================

    private static string ValidateId(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
        {
            throw new ArgumentException(
                "Invalid ObjectId.");
        }

        return objectId.ToString();
    }

    // ================= MAP TO DTO =================

    private static ReceiptResponseDto MapToDto(
        Receipt receipt)
    {
        return new ReceiptResponseDto
        {
            Id = receipt.Id,
            CompanyId = receipt.CompanyId,
            ReceiptNumber = receipt.ReceiptNumber,
            PaymentSubmissionId = receipt.PaymentSubmissionId,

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