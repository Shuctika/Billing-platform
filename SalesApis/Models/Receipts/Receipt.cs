using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SalesApis.enums;

public class Receipt : TenantEntity
{
    [BsonElement("receiptNumber")]
    public string ReceiptNumber { get; set; } =
        string.Empty;

    [BsonElement("paymentSubmissionId")]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonIgnoreIfNull]
    public string? PaymentSubmissionId { get; set; }

    [Required(ErrorMessage = "Customer ID is required.")]
    [BsonElement("customerId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } =
        string.Empty;

    [BsonElement("customerName")]
    public string CustomerName { get; set; } =
        string.Empty;

    [BsonElement("receiptDate")]
    public DateTime ReceiptDate { get; set; } =
        DateTime.UtcNow;

    [BsonElement("currency")]
    public string Currency { get; set; } = "GBP";

    [BsonElement("receivedAmount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal ReceivedAmount { get; set; }

    [BsonElement("paymentMethod")]
    [BsonRepresentation(BsonType.String)]
    public PaymentMethod PaymentMethod { get; set; }

    [BsonElement("transactionReference")]
    [BsonIgnoreIfNull]
    public string? TransactionReference { get; set; }

    [BsonElement("allocations")]
    public List<AllocationLine> Allocations
    { get; set; } = new();

    [BsonIgnore]
    public decimal AllocatedAmount =>
        Allocations.Sum(x => x.Amount);

    [BsonIgnore]
    public decimal UnallocatedAmount =>
        ReceivedAmount - AllocatedAmount;

    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public ReceiptStatus Status { get; set; } =
        ReceiptStatus.Draft;

    [BsonElement("notes")]
    [BsonIgnoreIfNull]
    public string? Notes { get; set; }

    [BsonElement("version")]
    public int Version { get; set; } = 1;
}