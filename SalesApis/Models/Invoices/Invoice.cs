using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class Invoice : TenantEntity
{

    [BsonElement("invoiceNumber")]
    public string InvoiceNumber { get; set; } = string.Empty;

    [BsonElement("purchaseDate")]
    public DateTime PurchaseDate { get; set; }

    [BsonElement("dueDate")]
    public DateTime DueDate { get; set; }

    [BsonElement("currency")]
    public string Currency { get; set; } = "GBP";


    [BsonElement("customerId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } = string.Empty;

    [BsonElement("customerName")]
    public string CustomerName { get; set; } = string.Empty;

    [BsonElement("billingAddress")]
    public string BillingAddress { get; set; } = string.Empty;

    [BsonElement("customerGstNumber")]
    [BsonIgnoreIfNull]
    public string? CustomerGstNumber { get; set; }

    [BsonElement("sellerName")]
    public string SellerName { get; set; } = string.Empty;

    [BsonElement("sellerAddress")]
    public string SellerAddress { get; set; } = string.Empty;

    [BsonElement("sellerGstNumber")]
    [BsonIgnoreIfNull]
    public string? SellerGstNumber { get; set; }


    // INVOICE ITEMS

    [BsonElement("items")]
    public List<InvoiceItem> Items { get; set; } = new();


    // FINANCIAL INFORMATION

    [BsonElement("subTotal")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal SubTotal { get; set; }

    [BsonElement("taxAmount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TaxAmount { get; set; }

    [BsonElement("totalAmount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TotalAmount { get; set; }


    // PAYMENT INFORMATION

    [BsonElement("paidAmount")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal PaidAmount { get; set; } = 0;

    [BsonIgnore]
    public decimal OutstandingAmount =>
        TotalAmount - PaidAmount;

    [BsonElement("paymentStatus")]
    [BsonRepresentation(BsonType.String)]
    public PaymentStatus PaymentStatus { get; set; }
        = PaymentStatus.Unpaid;


    // INVOICE STATUS

    [BsonElement("invoiceStatus")]
    [BsonRepresentation(BsonType.String)]
    public InvoiceStatus InvoiceStatus { get; set; }
        = InvoiceStatus.Draft;

    [BsonElement("notes")]
    [BsonIgnoreIfNull]
    public string? Notes { get; set; }

    // PUBLIC INVOICE ACCESS

    [BsonElement("publicToken")]
    [BsonIgnoreIfNull]
    public string? PublicToken { get; set; }
    [BsonElement("publicLinkActive")]
    public bool PublicLinkActive { get; set; } = false;

    [BsonElement("version")]
    public int Version { get; set; } = 1;
    [BsonElement("issuedAt")]
    [BsonIgnoreIfNull]
    public DateTime? IssuedAt { get; set; }

    [BsonElement("cancelledAt")]
    [BsonIgnoreIfNull]
    public DateTime? CancelledAt { get; set; }
    public void RecalculatePayment()
    {
        PaidAmount = Math.Round(Items.Sum(i => i.PaidAmount), 2);

        PaymentStatus =
            PaidAmount <= 0 ? PaymentStatus.Unpaid :
            PaidAmount < TotalAmount ? PaymentStatus.PartiallyPaid :
                                        PaymentStatus.Paid;
    }
}