using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

public class Customer : TenantEntity
{
    [Required(ErrorMessage = "Customer name is required.")]
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Invalid email address.")]
    [BsonElement("email")]
    [BsonIgnoreIfNull]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Invalid phone number.")]
    [BsonElement("phone")]
    [BsonIgnoreIfNull]
    public string? Phone { get; set; }

    [BsonElement("gstNumber")]
    [BsonIgnoreIfNull]
    public string? GstNumber { get; set; }

    [Required(ErrorMessage = "Billing address is required.")]
    [BsonElement("billingAddress")]
    public string BillingAddress { get; set; } = string.Empty;

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("creditBalances")]
    public List<CustomerCredit> CreditBalances { get; set; }
    = new();
}