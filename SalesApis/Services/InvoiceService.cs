using System.Security.Cryptography;
using MongoDB.Bson;
using SalesApis.enums;
using SalesApis.Repository;
using SalesApis.Repository.Interfaces;

public class InvoiceService(
    IInvoiceRepository invoiceRepository,
    ICompanyRepository companyRepository,
    ICustomerRepository customerRepository,
    IProductRepository productRepository,
    IDocumentCounterRepository counterRepository,
    ICustomerService customerService,
    IConfiguration configuration
) : IInvoiceService
{
    private readonly IInvoiceRepository _invoices =
        invoiceRepository;

    private readonly ICompanyRepository _companies =
        companyRepository;

    private readonly ICustomerRepository _customers =
        customerRepository;

    private readonly IProductRepository _products =
        productRepository;

    private readonly IDocumentCounterRepository _counters =
        counterRepository;
    private readonly ICustomerService _customerService =
        customerService;
    private readonly string _frontendBaseUrl =
        (configuration["Frontend:BaseUrl"]?? throw new InvalidOperationException
        ("Frontend BaseUrl is not configured.")).TrimEnd('/');

    public async Task<string> GetNextInvoiceNumberAsync(
        string companyId
    )
    {
        await ValidateCompanyAsync(companyId);
        var number = await _counters.PeekNextNumberAsync(
            companyId,
            DocumentType.Invoice
        );
        return $"INV-{number:D5}";
    }
    public async Task<InvoiceResponseDto> CreateInvoiceAsync(
    string companyId,
    CreateInvoiceDto dto)
    {
        // 1. VALIDATE COMPANY

        var company = await ValidateCompanyAsync(companyId);
        bool hasExistingCustomer =
            !string.IsNullOrWhiteSpace(dto.CustomerId);

        bool hasNewCustomer =
            dto.NewCustomer != null;

        if (hasExistingCustomer == hasNewCustomer)
        {
            throw new ArgumentException(
                "Provide either CustomerId or NewCustomer, not both."
            );
        }

        ValidateDates(dto.PurchaseDate, dto.DueDate);

        var currency = NormalizeCurrency(dto.Currency);


        // 4. VALIDATE INVOICE ITEMS

        if (dto.Items == null || dto.Items.Count == 0)
        {
            throw new ArgumentException(
                "Invoice must have at least one item."
            );
        }

        var invoiceItems = new List<InvoiceItem>();

        foreach (var item in dto.Items)
        {
            var product = await ResolveProductAsync(
                companyId,
                item
            );

            var invoiceItem = BuildInvoiceItem(
                product,
                item
            );

            invoiceItems.Add(invoiceItem);
        }

        var customer = await ResolveCustomerAsync(
            companyId,
            dto
        );

        var invoice = new Invoice
        {
            CompanyId = companyId,

            CustomerId = customer.Id,
            CustomerName = customer.Name,
            BillingAddress = customer.BillingAddress,
            CustomerGstNumber = customer.GstNumber,

            SellerName = company.Name,
            SellerAddress = company.Address,
            SellerGstNumber = company.GstNumber,

            PurchaseDate = dto.PurchaseDate!.Value.Date,
            DueDate = dto.DueDate!.Value.Date,
            Currency = currency,
            Items = invoiceItems,
            Notes = dto.Notes?.Trim(),
            PublicToken = GeneratePublicToken(),
            PublicLinkActive = false,
            PaidAmount = 0,
            PaymentStatus = PaymentStatus.Unpaid,
            InvoiceStatus = InvoiceStatus.Draft,

            Version = 1
        };
        CalculateInvoiceTotals(invoice);
        var number = await _counters.GetNextNumberAsync(
            companyId,
            DocumentType.Invoice
        );

        invoice.InvoiceNumber = $"INV-{number:D5}";
        await _invoices.CreateAsync(invoice);
        return MapToDto(invoice);
    }


    public async Task<List<InvoiceResponseDto>> GetAllAsync(
    string companyId)
    {
        await ValidateCompanyAsync(companyId);

        var invoices = await _invoices.GetAllAsync(
            companyId
        );

        return invoices.Select(MapToDto).ToList();
    }

    public async Task<InvoiceResponseDto?> GetByIdAsync(
    string companyId,
    string invoiceId)
    {
        await ValidateCompanyAsync(companyId);

        ValidateObjectId(invoiceId, nameof(invoiceId));

        var invoice = await _invoices.GetByIdAsync(
            companyId,
            invoiceId
        );
        return invoice == null
            ? null
            : MapToDto(invoice);
    }

    public async Task<InvoiceResponseDto> UpdateAsync(
    string companyId,
    string invoiceId,
    UpdateInvoiceDto dto)
    {
        var invoice = await GetEditableInvoiceAsync(
            companyId,
            invoiceId,
            dto.Version
        );

        var customer = await ValidateCustomerAsync(
            companyId,
            dto.CustomerId
        );

        ValidateDates(
            dto.PurchaseDate,
            dto.DueDate
        );

        invoice.CustomerId = customer.Id;
        invoice.CustomerName = customer.Name;
        invoice.BillingAddress = customer.BillingAddress;
        invoice.CustomerGstNumber = customer.GstNumber;
        invoice.PurchaseDate = dto.PurchaseDate!.Value.Date;
        invoice.DueDate = dto.DueDate!.Value.Date;

        invoice.Currency = NormalizeCurrency(dto.Currency);

        invoice.Notes = dto.Notes?.Trim();

        return await SaveInvoiceAsync(
            invoice,
            dto.Version
        );
    }
    public async Task<InvoiceResponseDto> AddItemAsync(
    string companyId,
    string invoiceId,
    AddInvoiceItemDto dto)
    {
        var invoice = await GetEditableInvoiceAsync(
            companyId,
            invoiceId,
            dto.Version
        );

        var product = await ResolveProductAsync(
        companyId,
        dto
    );

        var item = BuildInvoiceItem(
            product,
            dto
        );

        invoice.Items.Add(item);

        CalculateInvoiceTotals(invoice);

        return await SaveInvoiceAsync(
            invoice,
            dto.Version
        );
    }
    public async Task<InvoiceResponseDto> UpdateItemAsync(
    string companyId,
    string invoiceId,
    string itemId,
    UpdateInvoiceItemDto dto)
    {
        var invoice = await GetEditableInvoiceAsync(
            companyId,
            invoiceId,
            dto.Version
        );
        ValidateObjectId(itemId, nameof(itemId));

        var item = invoice.Items
            .FirstOrDefault(x => x.Id == itemId);

        if (item == null)
        {
            throw new KeyNotFoundException(
                "Invoice item not found."
            );
        }

        ValidateItemValues(
            dto.Quantity,
            dto.UnitPrice,
            dto.TaxRate
        );

        if (string.IsNullOrWhiteSpace(dto.AccountCode))
        {
            throw new ArgumentException(
                "Account code is required."
            );
        }

        // Check whether the product has changed
        bool hasProductId = !string.IsNullOrWhiteSpace(dto.ProductId);
        bool productChanged =
    (!string.IsNullOrWhiteSpace(dto.ProductId) &&
     dto.ProductId != item.ProductId)
    ||
    (string.IsNullOrWhiteSpace(dto.ProductId) &&
     (
         !string.Equals(
             dto.ProductName?.Trim(),
             item.ItemName?.Trim(),
             StringComparison.OrdinalIgnoreCase
         )
         ||
         dto.ItemType != item.ItemType
     ));

        if (productChanged)
        {
            var product = await ResolveProductAsync(companyId, dto);

            item.ProductId = product.Id;
            item.ItemName = product.Name;
            item.ItemType = product.ItemType;
        }

        if (productChanged)
        {
            var product = await ResolveProductAsync(
                companyId,
                dto
            );

            item.ProductId = product.Id;
            item.ItemName = product.Name;
            item.ItemType = product.ItemType;
        }
        item.Description = dto.Description?.Trim();
        item.AccountCode = dto.AccountCode.Trim();
        item.Quantity = dto.Quantity;
        item.UnitPrice = dto.UnitPrice;
        item.TaxRate = dto.TaxRate;
        // Recalculate amounts
        CalculateInvoiceTotals(invoice);
        return await SaveInvoiceAsync(
            invoice,
            dto.Version
        );
    }
    public async Task<InvoiceResponseDto> RemoveItemAsync(
    string companyId,
    string invoiceId,
    string itemId,
    int version)
    {
        var invoice = await GetEditableInvoiceAsync(
            companyId,
            invoiceId,
            version
        );
        ValidateObjectId(itemId, nameof(itemId));
        var item = invoice.Items.FirstOrDefault(
            x => x.Id == itemId
        );
        if (item == null)
        {
            throw new KeyNotFoundException(
                "Invoice item not found."
            );
        }
        if (invoice.Items.Count == 1)
        {
            throw new InvalidOperationException(
                "An invoice must contain at least one item."
            );
        }

        invoice.Items.Remove(item);

        CalculateInvoiceTotals(invoice);

        return await SaveInvoiceAsync(
            invoice,
            version
        );
    }
    public async Task<InvoiceResponseDto> ReorderItemsAsync(
    string companyId,
    string invoiceId,
    ReorderInvoiceItemsDto dto)
    {
        var invoice = await GetEditableInvoiceAsync(
            companyId,
            invoiceId,
            dto.Version
        );

        var itemMap = invoice.Items.ToDictionary(
            x => x.Id
        );

        if (dto.ItemIds.Count != invoice.Items.Count ||
            dto.ItemIds.Distinct().Count() != invoice.Items.Count ||
            dto.ItemIds.Any(id => !itemMap.ContainsKey(id)))
        {
            throw new ArgumentException(
                "Invalid invoice item order."
            );
        }

        invoice.Items = dto.ItemIds
            .Select(id => itemMap[id])
            .ToList();

        return await SaveInvoiceAsync(
            invoice,
            dto.Version
        );
    }
    public async Task<InvoiceResponseDto> IssueAsync(
    string companyId,
    string invoiceId,
    int version)
    {
        var invoice = await GetInvoiceOrThrowAsync(
            companyId,
            invoiceId
        );

        ValidateVersion(invoice, version);

        if (invoice.InvoiceStatus != InvoiceStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft invoices can be issued."
            );
        }

        invoice.InvoiceStatus = InvoiceStatus.Issued;

        return await SaveInvoiceAsync(
            invoice,
            version
        );
    }
    public async Task<InvoiceResponseDto> CancelAsync(
    string companyId,
    string invoiceId,
    int version)
    {
        var invoice = await GetInvoiceOrThrowAsync(
            companyId,
            invoiceId
        );
        ValidateVersion(invoice, version);
        if (invoice.InvoiceStatus == InvoiceStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "Invoice is already cancelled."
            );
        }
        if (invoice.PaidAmount > 0)
        {
            throw new InvalidOperationException(
                "Cannot cancel an invoice with payments."
            );
        }
        invoice.InvoiceStatus = InvoiceStatus.Cancelled;
        invoice.PublicLinkActive = false;
        return await SaveInvoiceAsync(invoice, version);
    }

    private static void ValidateObjectId(
    string id,
    string fieldName)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            throw new ArgumentException(
                $"Invalid {fieldName}: '{id}'."
            );
        }
    }

    private async Task<Company> ValidateCompanyAsync(
    string companyId)
    {
        ValidateObjectId(companyId, nameof(companyId));

        var company = await _companies.GetByIdAsync(
            companyId
        );

        if (company == null || !company.IsActive)
        {
            throw new KeyNotFoundException(
                "Active company not found."
            );
        }

        return company;
    }

    private async Task<Customer> ValidateCustomerAsync(
    string companyId,
    string customerId)
    {
        ValidateObjectId(customerId, nameof(customerId));

        var customer = await _customers.GetByIdAsync(
            companyId,
            customerId
        );

        if (customer == null || !customer.IsActive)
        {
            throw new KeyNotFoundException(
                "Active customer not found."
            );
        }

        return customer;
    }

    private async Task<Product> ValidateProductAsync(
    string companyId,
    string productId)
    {
        ValidateObjectId(productId, nameof(productId));

        var product = await _products.GetByIdAsync(
            companyId,
            productId
        );

        if (product == null || !product.IsActive)
        {
            throw new KeyNotFoundException(
                "Active product not found."
            );
        }

        return product;
    }

    private static void ValidateDates(
    DateTime? purchaseDate,
    DateTime? dueDate)
    {
        if (!purchaseDate.HasValue ||
            !dueDate.HasValue)
        {
            throw new ArgumentException(
                "Purchase date and due date are required."
            );
        }

        if (dueDate.Value.Date < purchaseDate.Value.Date)
        {
            throw new ArgumentException(
                "Due date cannot be before purchase date."
            );
        }
    }

    private static void ValidateItemValues(
    decimal quantity,
    decimal unitPrice,
    decimal taxRate)
    {
        if (quantity < 0.001m || quantity > 1000000m)
        {
            throw new ArgumentException(
                "Invalid quantity."
            );
        }

        if (unitPrice < 0 || unitPrice > 1000000000m)
        {
            throw new ArgumentException(
                "Invalid unit price."
            );
        }

        if (taxRate < 0 || taxRate > 100)
        {
            throw new ArgumentException(
                "Tax rate must be between 0 and 100."
            );
        }
    }

    private static string NormalizeCurrency(string currency)
    {
        var value = currency.Trim().ToUpperInvariant();

        string[] supportedCurrencies =
        {
        "GBP", "INR", "USD", "EUR"
    };

        if (!supportedCurrencies.Contains(value))
        {
            throw new ArgumentException(
                "Unsupported currency."
            );
        }

        return value;
    }

    private async Task<Invoice> GetInvoiceOrThrowAsync(
    string companyId,
    string invoiceId)
    {
        await ValidateCompanyAsync(companyId);

        ValidateObjectId(invoiceId, nameof(invoiceId));

        var invoice = await _invoices.GetByIdAsync(
            companyId,
            invoiceId
        );

        if (invoice == null)
        {
            throw new KeyNotFoundException(
                "Invoice not found."
            );
        }

        return invoice;
    }

    private static void ValidateVersion(
    Invoice invoice,
    int expectedVersion)
    {
        if (invoice.Version != expectedVersion)
        {
            throw new InvalidOperationException(
                "Invoice has been modified. Please refresh."
            );
        }
    }
    private async Task<Invoice> GetEditableInvoiceAsync(
    string companyId,
    string invoiceId,
    int version)
    {
        var invoice = await GetInvoiceOrThrowAsync(
            companyId,
            invoiceId
        );

        ValidateVersion(invoice, version);

        if (invoice.InvoiceStatus != InvoiceStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft invoices can be edited."
            );
        }

        if (invoice.PaidAmount > 0)
        {
            throw new InvalidOperationException(
                "Invoices with payments cannot be edited."
            );
        }

        return invoice;
    }

    private async Task<InvoiceResponseDto> SaveInvoiceAsync(
    Invoice invoice,
    int expectedVersion)
    {
        var result = await _invoices.UpdateAsync(
            invoice,
            expectedVersion
        );

        if (!result)
        {
            throw new InvalidOperationException(
                "Invoice has changed. Please refresh and retry."
            );
        }

        return MapToDto(invoice);
    }

    private static InvoiceItem BuildInvoiceItem(
    Product product,
    CreateInvoiceItemDto dto)
    {
        ValidateItemValues(
            dto.Quantity,
            dto.UnitPrice,
            dto.TaxRate
        );

        var item = new InvoiceItem
        {
            ProductId = product.Id,
            ItemName = product.Name,
            ItemType = product.ItemType,

            Description =
                dto.Description?.Trim() ??
                product.Description,

            AccountCode = dto.AccountCode.Trim(),

            Quantity = dto.Quantity,
            UnitPrice = dto.UnitPrice,
            TaxRate = dto.TaxRate
        };

        CalculateItemAmounts(item);

        return item;
    }

    private static void CalculateItemAmounts(
    InvoiceItem item)
    {
        item.NetAmount = Math.Round(
            item.Quantity * item.UnitPrice,
            2,
            MidpointRounding.AwayFromZero
        );

        item.TaxAmount = Math.Round(
            item.NetAmount * item.TaxRate / 100,
            2,
            MidpointRounding.AwayFromZero
        );

        item.TotalAmount =
            item.NetAmount + item.TaxAmount;
    }

    private static void CalculateInvoiceTotals(
    Invoice invoice)
    {
        foreach (var item in invoice.Items)
        {
            CalculateItemAmounts(item);
        }

        invoice.SubTotal = invoice.Items.Sum(
            x => x.NetAmount
        );

        invoice.TaxAmount = invoice.Items.Sum(
            x => x.TaxAmount
        );

        invoice.TotalAmount =
            invoice.SubTotal + invoice.TaxAmount;
    }

    private static InvoiceItemResponseDto MapItemToDto(
    InvoiceItem item)
    {
        return new InvoiceItemResponseDto
        {
            Id = item.Id,
            ProductId = item.ProductId,
            ItemName = item.ItemName,
            ItemType = item.ItemType.ToString(),

            Description = item.Description,
            AccountCode = item.AccountCode,

            Quantity = item.Quantity,
            UnitPrice = item.UnitPrice,

            NetAmount = item.NetAmount,
            TaxRate = item.TaxRate,
            TaxAmount = item.TaxAmount,
            TotalAmount = item.TotalAmount,
            PaidAmount=item.PaidAmount,
            DueAmount = item.DueAmount
        };
    }

    private string? BuildPublicLink(Invoice invoice)
    {
        if (!invoice.PublicLinkActive ||
            invoice.InvoiceStatus != InvoiceStatus.Issued ||
            string.IsNullOrWhiteSpace(invoice.PublicToken))
        {
            return null;
        }

        return $"{_frontendBaseUrl}/pay/invoice/{invoice.PublicToken}";
    }

    private InvoiceResponseDto MapToDto(
    Invoice invoice)
    {
        return new InvoiceResponseDto
        {
            Id = invoice.Id,
            CompanyId = invoice.CompanyId,

            InvoiceNumber = invoice.InvoiceNumber,

            CustomerId = invoice.CustomerId,
            CustomerName = invoice.CustomerName,
            BillingAddress = invoice.BillingAddress,
            CustomerGstNumber = invoice.CustomerGstNumber,

            SellerName = invoice.SellerName,
            SellerAddress = invoice.SellerAddress,
            SellerGstNumber = invoice.SellerGstNumber,

            PurchaseDate = invoice.PurchaseDate,
            DueDate = invoice.DueDate,
            Currency = invoice.Currency,

            Items = invoice.Items
                .Select(MapItemToDto)
                .ToList(),

            SubTotal = invoice.SubTotal,
            TaxAmount = invoice.TaxAmount,
            TotalAmount = invoice.TotalAmount,

            PaidAmount = invoice.PaidAmount,
            OutstandingAmount = invoice.OutstandingAmount,

            PaymentStatus = invoice.PaymentStatus.ToString(),
            InvoiceStatus = invoice.InvoiceStatus.ToString(),

            Notes = invoice.Notes,
            Version = invoice.Version,
            PublicLink=BuildPublicLink(invoice),
            PublicLinkActive = invoice.PublicLinkActive
        };
    }
    private async Task<CustomerResponseDto> ResolveCustomerAsync(
    string companyId,
    CreateInvoiceDto dto)
    {
        bool hasExistingCustomer =
            !string.IsNullOrWhiteSpace(dto.CustomerId);

        bool hasNewCustomer =
            dto.NewCustomer != null;

        // Reject if both or neither are provided
        if (hasExistingCustomer == hasNewCustomer)
        {
            throw new ArgumentException(
                "Provide either CustomerId or NewCustomer, not both."
            );
        }

        // Existing customer
        if (hasExistingCustomer)
        {
            var customer = await _customerService.GetByIdAsync(
                companyId,
                dto.CustomerId!
            );

            if (customer == null)
            {
                throw new KeyNotFoundException(
                    "Customer not found."
                );
            }

            return customer;
        }

        // Create new customer
        return await _customerService.CreateAsync(
            companyId,
            dto.NewCustomer!
        );
    }


    private async Task<Product> ResolveProductAsync(
        string companyId,
        CreateInvoiceItemDto dto)
    {
        // 1. Validate invoice-specific values

        ValidateItemValues(
            dto.Quantity,
            dto.UnitPrice,
            dto.TaxRate
        );

        if (string.IsNullOrWhiteSpace(dto.AccountCode))
        {
            throw new ArgumentException(
                "Account code is required."
            );
        }

        // 2. Existing product: retrieve it from the company

        if (!string.IsNullOrWhiteSpace(dto.ProductId))
        {
            return await ValidateProductAsync(
                companyId,
                dto.ProductId
            );
        }

        // 3. New product: validate required information

        if (string.IsNullOrWhiteSpace(dto.ProductName))
        {
            throw new ArgumentException(
                "Product name is required when creating a new product."
            );
        }

        if (!Enum.IsDefined(dto.ItemType))
        {
            throw new ArgumentException(
                "Invalid item type."
            );
        }

        var normalizedName = dto.ProductName
            .Trim()
            .ToUpperInvariant();

        // 4. Create the Product document.
        // BaseEntity automatically generates its ID.

        var product = new Product
        {
            CompanyId = companyId,
            Name = dto.ProductName.Trim(),
            NormalizedName = normalizedName,
            ProductCode = $"PRD-{ObjectId.GenerateNewId()}",
            Description = dto.Description?.Trim(),
            ItemType = dto.ItemType,
            AccountCode = dto.AccountCode.Trim(),
            UnitPrice = dto.UnitPrice,
            TaxRate = dto.TaxRate,
            IsActive = true
        };

        // 5. Reuse an existing product if another request
        // has already created the same company product.
        product.ProductCode = $"PRD-{product.Id}";
        var resolvedProduct =
            await _products.GetOrCreateAsync(product);

        if (!resolvedProduct.IsActive)
        {
            throw new InvalidOperationException(
                "This product is inactive."
            );
        }

        return resolvedProduct;
    }


    private static string GeneratePublicToken()
    {
        return Convert.ToHexString(
            RandomNumberGenerator.GetBytes(24)
        ).ToLowerInvariant();
    }

}