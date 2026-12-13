using System.ComponentModel.DataAnnotations;
using MongoDB.Bson.Serialization.Attributes;

public class Company : BaseEntity
{
    [Required(ErrorMessage = "Company name is required.")]
    [BsonElement("name")]
    public string Name { get; set; } 

    [Required(ErrorMessage = "Company code is required.")]
    [BsonElement("companyCode")]
    public string CompanyCode { get; set; } 

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email address.")]
    [BsonElement("email")]
    public string Email { get; set; } 

    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Invalid phone number.")]
    [BsonElement("phone")]
    public string Phone { get; set; } 

    [BsonElement("gstNumber")]
    [BsonIgnoreIfNull]
    public string? GstNumber { get; set; }

    [Required(ErrorMessage = "Company address is required.")]
    [BsonElement("address")]
    public string Address { get; set; } 

    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    [BsonElement("paymentSettings")]
    public List<CompanyPaymentSettings> PaymentSettings
    { get; set; } = new();
}