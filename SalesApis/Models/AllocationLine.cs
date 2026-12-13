using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class AllocationLine
{
    [BsonElement("invoiceId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string InvoiceId { get; set; } = string.Empty;

    [BsonElement("itemId")]
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonIgnoreIfNull]
    public string? ItemId { get; set; }

    [BsonElement("amount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Amount { get; set; }
}