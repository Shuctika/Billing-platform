using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class ReceiptAllocation
{
    [Required(ErrorMessage = "Invoice ID is required.")]
    [BsonElement("invoiceId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string InvoiceId { get; set; } = string.Empty;

    [BsonElement("allocatedAmount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal AllocatedAmount { get; set; }

    [BsonElement("allocatedAt")]
    public DateTime AllocatedAt { get; set; } =
        DateTime.UtcNow;
}