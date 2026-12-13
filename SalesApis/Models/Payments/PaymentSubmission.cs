using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SalesApis.enums;

public class PaymentSubmission : TenantEntity
{
    [BsonElement("invoiceId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string InvoiceId { get; set; } = string.Empty;

    [BsonElement("invoiceNumber")]
    public string InvoiceNumber { get; set; } = string.Empty;

    [BsonElement("customerId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } = string.Empty;

    [BsonElement("currency")]
    public string Currency { get; set; } = string.Empty;

    [BsonElement("amount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Amount { get; set; }

    [BsonElement("paidOn")]
    public DateTime PaidOn { get; set; }

    [BsonElement("method")]
    [BsonRepresentation(BsonType.String)]
    public PaymentMethod Method { get; set; }

    [BsonElement("referenceNumber")]
    [BsonIgnoreIfNull]
    public string? ReferenceNumber { get; set; }

    [BsonElement("payerName")]
    public string PayerName { get; set; } = string.Empty;

    [BsonElement("payerEmail")]
    [BsonIgnoreIfNull]
    public string? PayerEmail { get; set; }

    [BsonElement("payerPhone")]
    [BsonIgnoreIfNull]
    public string? PayerPhone { get; set; }

    [BsonElement("remarks")]
    [BsonIgnoreIfNull]
    public string? Remarks { get; set; }

    [BsonElement("proofFileName")]
    [BsonIgnoreIfNull]
    public string? ProofFileName { get; set; }

    [BsonElement("suggestedAllocations")]
    public List<AllocationLine> SuggestedAllocations
    { get; set; } = new();

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public PaymentSubmissionStatus Status { get; set; }
        = PaymentSubmissionStatus.Submitted;

    [BsonElement("rejectReason")]
    [BsonIgnoreIfNull]
    public string? RejectReason { get; set; }

    [BsonElement("reviewedBy")]
    [BsonIgnoreIfNull]
    public string? ReviewedBy { get; set; }

    [BsonElement("reviewedAt")]
    [BsonIgnoreIfNull]
    public DateTime? ReviewedAt { get; set; }

    [BsonElement("receiptId")]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonIgnoreIfNull]
    public string? ReceiptId { get; set; }
}