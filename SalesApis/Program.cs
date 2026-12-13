
using SalesApis.Repository;
using SalesApis.Repository.Interfaces;
using SalesApis.Services;
using SalesApis.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ================= CONTROLLERS =================

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ================= AUTHORIZATION =================

builder.Services.AddAuthorization();

// ================= DATABASE =================

builder.Services.AddSingleton<MongoDbContext>();

// ================= UNIT OF WORK =================

builder.Services.AddScoped<
    IMongoUnitOfWork,
    MongoUnitOfWork>();

// ================= REPOSITORIES =================

builder.Services.AddScoped<
    ICompanyRepository,
    CompanyRepository>();

builder.Services.AddScoped<
    ICustomerRepository,
    CustomerRepository>();

builder.Services.AddScoped<
    IProductRepository,
    ProductRepository>();

builder.Services.AddScoped<
    IInvoiceRepository,
    InvoiceRepository>();

builder.Services.AddScoped<
    IDocumentCounterRepository,
    DocumentCounterRepository>();

builder.Services.AddScoped<
    IPaymentSubmissionRepository,
    PaymentSubmissionRepository>();

builder.Services.AddScoped<
    IReceiptRepository,
    ReceiptRepository>();

// ================= SERVICES =================

builder.Services.AddScoped<
    ICompanyService,
    CompanyService>();

builder.Services.AddScoped<
    ICustomerService,
    CustomerService>();

builder.Services.AddScoped<
    IInvoiceService,
    InvoiceService>();

builder.Services.AddScoped<
    IPublicInvoiceService,
    PublicInvoiceService>();

builder.Services.AddScoped<
    IPaymentProofService,
    PaymentProofService>();

builder.Services.AddScoped<
    IPaymentSubmissionService,
    PaymentSubmissionService>();

builder.Services.AddScoped<
    IReceiptService,
    ReceiptService>();

// ProductService registration will be added
// after completing Product CRUD.

var app = builder.Build();

// ================= MIDDLEWARE =================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
