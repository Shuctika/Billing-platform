
using MongoDB.Bson;
using MongoDB.Driver;
using SalesApis.enums;
using SalesApis.Repository.Interfaces;
using SalesApis.Services.Interfaces;

namespace SalesApis.Services;

public class PublicInvoiceService(
    IInvoiceRepository invoiceRepository,
    ICompanyRepository companyRepository,
    IPaymentSubmissionRepository paymentRepository,
    IReceiptRepository receiptRepository,
    IPaymentProofService proofService,
    ICustomerRepository customerRepository
    ILogger<PublicInvoiceService> logger)
    : IPublicInvoiceService
{
    private readonly IInvoiceRepository
        _invoiceRepository = invoiceRepository;

    private readonly ICompanyRepository
        _companyRepository = companyRepository;

    private readonly IPaymentSubmissionRepository
        _paymentRepository = paymentRepository;

    private readonly IReceiptRepository
        _receiptRepository = receiptRepository;

    private readonly IPaymentProofService
        _proofService = proofService;
    private readonly ICustomerRepository _customerRepository = customerRepository;


    public async Task<PublicInvoiceDto> GetInvoiceAsync(
        string token)
    {
        var invoice = await GetPublicInvoiceAsync(token);

        var settings =
            await _companyRepository.GetPaymentSettingsAsync(
                invoice.CompanyId);

        var paymentSettings = settings?
            .FirstOrDefault(x =>
                x.Currency == invoice.Currency &&
                x.IsActive);

        var submissions =
            await _paymentRepository.GetByInvoiceIdAsync(
                invoice.CompanyId,
                invoice.Id);

        var receipts =
            await _receiptRepository.GetByInvoiceIdAsync(
                invoice.CompanyId,
                invoice.Id);

        decimal pendingAmount = submissions
            .Where(x =>
                x.Status ==
                PaymentSubmissionStatus.Submitted)
            .Sum(x => x.Amount);

        var paymentHistory =
            new List<PublicPaymentHistoryDto>();

        // Pending and rejected submissions

        foreach (var submission in submissions)
        {
            if (submission.Status ==
                PaymentSubmissionStatus.Approved)
            {
                continue;
            }

            paymentHistory.Add(
                new PublicPaymentHistoryDto
                {
                    PaidOn = submission.PaidOn,

                    Amount = submission.Amount,

                    Method = submission.Method.ToString(),

                    Status = submission.Status.ToString()
                });
        }

        // Actual approved allocations

        foreach (var receipt in receipts)
        {
            decimal allocatedAmount = receipt.Allocations

                .Where(x =>
                    x.InvoiceId == invoice.Id)

                .Sum(x => x.Amount);

            if (allocatedAmount <= 0)
                continue;

            paymentHistory.Add(
                new PublicPaymentHistoryDto
                {
                    PaidOn = receipt.ReceiptDate,

                    Amount = allocatedAmount,

                    Method = receipt.PaymentMethod.ToString(),

                    Status = "Approved"
                });
        }

        return new PublicInvoiceDto
        {
            InvoiceNumber = invoice.InvoiceNumber,

            SellerName = invoice.SellerName,

            SellerAddress = invoice.SellerAddress,

            SellerGstNumber = invoice.SellerGstNumber,

            CustomerName = invoice.CustomerName,

            PurchaseDate = invoice.PurchaseDate,

            DueDate = invoice.DueDate,

            Currency = invoice.Currency,

            SubTotal = invoice.SubTotal,

            TaxAmount = invoice.TaxAmount,

            TotalAmount = invoice.TotalAmount,

            PaidAmount = invoice.PaidAmount,

            OutstandingAmount = invoice.OutstandingAmount,

            PendingVerificationAmount = pendingAmount,

            PaymentStatus =
                invoice.PaymentStatus.ToString(),

            Items = invoice.Items
                .Select(MapItemToDto)
                .ToList(),

            PaymentInstructions =
                paymentSettings is null
                    ? null
                    : MapPaymentInstructions(
                        paymentSettings),

            PaymentHistory = paymentHistory

                .OrderByDescending(x => x.PaidOn)

                .ToList()
        };
    }


    public async Task<PublicPaymentSubmissionResponseDto>
        SubmitPaymentAsync(
            string token,
            SubmitPaymentDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var invoice =
            await GetPublicInvoiceAsync(token);

        ValidatePayment(dto);

        var customer = await _customerRepository.GetByIdAsync(
            invoice.CompanyId,
            invoice.CustomerId
        );

        if (customer is null)
        {
            throw new KeyNotFoundException(
                "Customer not found."
            );
        }

        decimal amount = RoundMoney(dto.Amount);

        var referenceNumber =
            Normalize(dto.ReferenceNumber)?
                .ToUpperInvariant();

        // Duplicate transaction reference check

        if (referenceNumber is not null)
        {
            bool exists =
                await _paymentRepository
                    .ExistsByReferenceAsync(
                        invoice.CompanyId,
                        referenceNumber);

            if (exists)
            {
                throw new InvalidOperationException(
                    "This payment reference has " +
                    "already been submitted.");
            }
        }

        var suggestedAllocations =
            BuildSuggestedAllocations(
                invoice,
                dto.SuggestedAllocations,
                amount);

        string? proofFileName = null;

        if (dto.ProofFile is not null)
        {
            proofFileName =
                await _proofService.SaveAsync(
                    dto.ProofFile);
        }

        var submission = new PaymentSubmission
        {
            Id = ObjectId.GenerateNewId().ToString(),

            CompanyId = invoice.CompanyId,

            InvoiceId = invoice.Id,

            InvoiceNumber = invoice.InvoiceNumber,

            CustomerId = invoice.CustomerId,

            Currency = invoice.Currency,

            Amount = amount,

            PaidOn = dto.PaidOn!.Value,

            Method = dto.Method!.Value,

            ReferenceNumber = referenceNumber,
            PayerName = customer.Name,
            PayerEmail = customer.Email,
            PayerPhone = customer.Phone,
            Remarks = Normalize(dto.Remarks),
            ProofFileName = proofFileName,
            SuggestedAllocations = suggestedAllocations,
            Status = PaymentSubmissionStatus.Submitted,

            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await _paymentRepository.CreateAsync(
                submission);
        }
        catch (MongoWriteException ex)
            when (ex.WriteError?.Category ==
                  ServerErrorCategory.DuplicateKey)
        {
            await CleanupProofAsync(proofFileName);

            throw new InvalidOperationException(
                "This payment has already been submitted.",
                ex);
        }
        catch
        {
            // The database write outcome may be uncertain.
            // Retain the proof for reconciliation rather
            // than risk deleting a referenced file.

            logger.LogError(
                "Payment submission {SubmissionId} failed " +
                "or its database outcome is uncertain.",
                submission.Id);

            throw;
        }

        return new PublicPaymentSubmissionResponseDto
        {
            InvoiceNumber = submission.InvoiceNumber,

            Amount = submission.Amount,

            Currency = submission.Currency,

            Status = submission.Status.ToString(),

            SubmittedAt = submission.CreatedAt
        };
    }


    // ================= VALIDATE PUBLIC TOKEN =================

    private async Task<Invoice> GetPublicInvoiceAsync(
        string token)
    {
        if (string.IsNullOrWhiteSpace(token) ||
            token.Length != 48 ||
            !token.All(Uri.IsHexDigit))
        {
            throw new KeyNotFoundException(
                "Invoice link is invalid or unavailable.");
        }

        var invoice =
            await _invoiceRepository.GetByPublicTokenAsync(
                token.ToLowerInvariant());

        if (invoice is null)
        {
            throw new KeyNotFoundException(
                "Invoice link is invalid or unavailable.");
        }

        return invoice;
    }


    // ================= VALIDATE PAYMENT =================

    private static void ValidatePayment(
        SubmitPaymentDto dto)
    {
        if (dto.Amount <= 0 ||
            dto.Amount > 1000000000m ||
            dto.Amount != RoundMoney(dto.Amount))
        {
            throw new ArgumentException(
                "Invalid payment amount.");
        }

        if (!dto.PaidOn.HasValue)
        {
            throw new ArgumentException(
                "Payment date is required.");
        }

        if (dto.PaidOn.Value.Date >
            DateTime.UtcNow.Date)
        {
            throw new ArgumentException(
                "Payment date cannot be in the future.");
        }

        if (!dto.Method.HasValue ||
            !Enum.IsDefined(dto.Method.Value))
        {
            throw new ArgumentException(
                "Invalid payment method.");
        }

        bool referenceRequired =
            dto.Method is PaymentMethod.UPI
            or PaymentMethod.BankTransfer
            or PaymentMethod.Cheque;

        if (referenceRequired &&
            string.IsNullOrWhiteSpace(
                dto.ReferenceNumber))
        {
            throw new ArgumentException(
                "Transaction reference is required.");
        }

        if (dto.ReferenceNumber?.Length > 100)
        {
            throw new ArgumentException(
                "Transaction reference is too long.");
        }

        if (string.IsNullOrWhiteSpace(dto.PayerName) ||
            dto.PayerName.Length > 150)
        {
            throw new ArgumentException(
                "Invalid payer name.");
        }
    }


    // ================= SUGGESTED ALLOCATIONS =================

    private static List<AllocationLine>
        BuildSuggestedAllocations(
            Invoice invoice,
            List<AllocationLine>? allocations,
            decimal receivedAmount)
    {
        var result = new List<AllocationLine>();

        if (allocations is null ||
            allocations.Count == 0)
        {
            return result;
        }

        if (allocations.Count > 500)
        {
            throw new ArgumentException(
                "Too many allocation lines.");
        }

        var items = invoice.Items.ToDictionary(
            x => x.Id);

        var itemAllocations =
            new Dictionary<string, decimal>();

        decimal total = 0;

        foreach (var allocation in allocations)
        {
            if (allocation is null)
            {
                throw new ArgumentException(
                    "Invalid allocation.");
            }

            decimal amount =
                RoundMoney(allocation.Amount);

            if (amount <= 0 ||
                amount != allocation.Amount)
            {
                throw new ArgumentException(
                    "Invalid allocation amount.");
            }

            total += amount;

            if (total > receivedAmount)
            {
                throw new ArgumentException(
                    "Allocations exceed payment amount.");
            }

            if (total > invoice.OutstandingAmount)
            {
                throw new ArgumentException(
                    "Suggested allocations exceed invoice due.");
            }

            string? itemId = null;

            if (!string.IsNullOrWhiteSpace(
                allocation.ItemId))
            {
                if (!ObjectId.TryParse(
                    allocation.ItemId,
                    out var parsedId))
                {
                    throw new ArgumentException(
                        "Invalid item ID.");
                }

                itemId = parsedId.ToString();

                if (!items.TryGetValue(
                    itemId,
                    out var item))
                {
                    throw new ArgumentException(
                        "Item does not belong to this invoice.");
                }

                decimal cumulativeAmount =
                    itemAllocations.GetValueOrDefault(
                        itemId) + amount;

                if (cumulativeAmount > item.DueAmount)
                {
                    throw new ArgumentException(
                        "Suggested allocation exceeds item due.");
                }

                itemAllocations[itemId] =
                    cumulativeAmount;
            }

            result.Add(new AllocationLine
            {
                // Never trust a public client's invoice ID.
                InvoiceId = invoice.Id,

                ItemId = itemId,

                Amount = amount
            });
        }

        return result;
    }


    // ================= CLEANUP PROOF =================

    private async Task CleanupProofAsync(
        string? fileName)
    {
        if (fileName is null)
            return;

        try
        {
            await _proofService.DeleteAsync(fileName);
        }
        catch (Exception ex)
        {
            logger.LogError(
                ex,
                "Unable to remove unused payment proof.");
        }
    }


    // ================= HELPERS =================

    private static decimal RoundMoney(decimal amount)
    {
        return Math.Round(
            amount,
            2,
            MidpointRounding.AwayFromZero);
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }


    // ================= ITEM MAPPING =================

    private static PublicInvoiceItemDto MapItemToDto(
        InvoiceItem item)
    {
        return new PublicInvoiceItemDto
        {
            Id = item.Id,

            ItemName = item.ItemName,

            Description = item.Description,

            Quantity = item.Quantity,

            UnitPrice = item.UnitPrice,

            NetAmount = item.NetAmount,

            TaxRate = item.TaxRate,

            TaxAmount = item.TaxAmount,

            TotalAmount = item.TotalAmount,

            PaidAmount = item.PaidAmount,

            DueAmount = item.DueAmount
        };
    }


    // ================= PAYMENT SETTINGS MAPPING =================

    private static PublicPaymentInstructionsDto
        MapPaymentInstructions(
            CompanyPaymentSettings settings)
    {
        return new PublicPaymentInstructionsDto
        {
            AccountHolderName = settings.AccountHolderName,

            BankName = settings.BankName,

            AccountNumber = settings.AccountNumber,

            IfscCode = settings.IfscCode,

            SortCode = settings.SortCode,

            Iban = settings.Iban,

            SwiftCode = settings.SwiftCode,

            UpiId = settings.UpiId,

            Instructions = settings.Instructions
        };
    }
}
