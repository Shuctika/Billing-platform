public interface IInvoiceService
{
    // INVOICE NUMBER
    Task<string> GetNextInvoiceNumberAsync(
        string companyId
    );

    // CREATE
    Task<InvoiceResponseDto> CreateInvoiceAsync(
        string companyId,
        CreateInvoiceDto dto
    );

    // READ
    Task<List<InvoiceResponseDto>> GetAllAsync(
        string companyId
    );

    Task<InvoiceResponseDto?> GetByIdAsync(
        string companyId,
        string invoiceId
    );

    // UPDATE INVOICE
    Task<InvoiceResponseDto> UpdateAsync(
        string companyId,
        string invoiceId,
        UpdateInvoiceDto dto
    );

    // ADD ITEM
    Task<InvoiceResponseDto> AddItemAsync(
        string companyId,
        string invoiceId,
        AddInvoiceItemDto dto
    );

    // UPDATE ITEM
    Task<InvoiceResponseDto> UpdateItemAsync(
        string companyId,
        string invoiceId,
        string itemId,
        UpdateInvoiceItemDto dto
    );

    // REMOVE ITEM
    Task<InvoiceResponseDto> RemoveItemAsync(
        string companyId,
        string invoiceId,
        string itemId,
        int version
    );

    // REORDER ITEMS
    Task<InvoiceResponseDto> ReorderItemsAsync(
        string companyId,
        string invoiceId,
        ReorderInvoiceItemsDto dto
    );

    // ISSUE INVOICE
    Task<InvoiceResponseDto> IssueAsync(
        string companyId,
        string invoiceId,
        int version
    );

    // CANCEL INVOICE
    Task<InvoiceResponseDto> CancelAsync(
        string companyId,
        string invoiceId,
        int version
    );
    
}