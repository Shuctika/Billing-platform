using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SalesApis.enums;

public class InvoiceItem
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } =
        ObjectId.GenerateNewId().ToString();

    [BsonElement("productId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string ProductId { get; set; } = string.Empty;

    [BsonElement("itemName")]
    public string ItemName { get; set; } = string.Empty;

    [BsonElement("itemType")]
    [BsonRepresentation(BsonType.String)]
    public ItemTypes ItemType { get; set; }

    [BsonElement("description")]
    [BsonIgnoreIfNull]
    public string? Description { get; set; }

    [BsonElement("accountCode")]
    public string AccountCode { get; set; } = string.Empty;

    [BsonElement("quantity")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Quantity { get; set; }

    [BsonElement("unitPrice")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal UnitPrice { get; set; }

    [BsonElement("netAmount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal NetAmount { get; set; }

    [BsonElement("taxRate")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TaxRate { get; set; }

    [BsonElement("taxAmount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TaxAmount { get; set; }

    [BsonElement("totalAmount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TotalAmount { get; set; }

    [BsonElement("paidAmount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal PaidAmount { get; set; } = 0;

    [BsonIgnore]
    public decimal DueAmount => TotalAmount - PaidAmount;
}