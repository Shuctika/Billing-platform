using MongoDB.Bson.Serialization.Attributes;

public class CompanyPaymentSettings
{
    [BsonElement("currency")]
    public string Currency { get; set; } = "GBP";

    [BsonElement("accountHolderName")]
    [BsonIgnoreIfNull]
    public string? AccountHolderName { get; set; }

    [BsonElement("bankName")]
    [BsonIgnoreIfNull]
    public string? BankName { get; set; }

    [BsonElement("accountNumber")]
    [BsonIgnoreIfNull]
    public string? AccountNumber { get; set; }

    [BsonElement("ifscCode")]
    [BsonIgnoreIfNull]
    public string? IfscCode { get; set; }

    [BsonElement("sortCode")]
    [BsonIgnoreIfNull]
    public string? SortCode { get; set; }

    [BsonElement("iban")]
    [BsonIgnoreIfNull]
    public string? Iban { get; set; }

    [BsonElement("swiftCode")]
    [BsonIgnoreIfNull]
    public string? SwiftCode { get; set; }

    [BsonElement("upiId")]
    [BsonIgnoreIfNull]
    public string? UpiId { get; set; }

    [BsonElement("instructions")]
    [BsonIgnoreIfNull]
    public string? Instructions { get; set; }

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;
}