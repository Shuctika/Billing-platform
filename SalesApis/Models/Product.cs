using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SalesApis.enums;

public class Product : TenantEntity
{
    [Required]
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [BsonElement("productCode")]
    public string ProductCode { get; set; } = string.Empty;

    [BsonElement("description")]
    [BsonIgnoreIfNull]
    public string? Description { get; set; }

    [BsonElement("itemType")]
    [BsonRepresentation(BsonType.String)]
    public ItemTypes ItemType { get; set; }
        = ItemTypes.Product;

    [BsonElement("accountCode")]
    public string AccountCode { get; set; } = string.Empty;

    [BsonElement("unitPrice")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal UnitPrice { get; set; }

    [BsonElement("taxRate")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TaxRate { get; set; }

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("normalizedName")]
    public string NormalizedName { get; set; }
    = string.Empty;
}