using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public abstract class TenantEntity : BaseEntity
{
    [BsonElement("companyId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CompanyId { get; set; }= string.Empty;
}