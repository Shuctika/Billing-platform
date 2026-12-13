using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class DocumentCounter : TenantEntity
{
    [BsonElement("documentType")]
    [BsonRepresentation(BsonType.String)]
    public DocumentType DocumentType { get; set; }

    [BsonElement("lastNumber")]
    public long LastNumber { get; set; }
}