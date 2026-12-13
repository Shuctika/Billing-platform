using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class CustomerCredit
{
    [BsonElement("currency")]
    public string Currency { get; set; } = string.Empty;

    [BsonElement("balance")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Balance { get; set; }
}