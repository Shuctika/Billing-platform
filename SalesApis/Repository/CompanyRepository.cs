using System.Diagnostics.Contracts;
using MongoDB.Driver;
using SalesApis.Repository.Interfaces;

namespace SalesApis.Repository
{
    public class CompanyRepository(MongoDbContext context) : ICompanyRepository
    {
        private readonly IMongoCollection<Company> _companies = context.Companies;
        

        public async Task CreateCompanyAsync(Company company)
        {
            await _companies.InsertOneAsync(company);
        }
        public async Task<List<Company>> GetAllAsync()
        {
            return await _companies.Find(x => x.IsActive).SortBy(x => x.Name).ToListAsync();
        }
        public async Task<Company?> GetByIdAsync(string id)
        {
            return await _companies.Find(x => x.Id == id && x.IsActive).FirstOrDefaultAsync();
        }
        public async Task<bool> ExistsByCodeAndEmailAsync(string companyCode,string email)
        {
            return await _companies.Find(x => x.CompanyCode == companyCode && x.Email==email && x.IsActive).AnyAsync();
        }
        public async Task<bool> UpdateAsync(Company company)
        {
            var filter = Builders<Company>.Filter.Where(x => x.Id == company.Id && x.IsActive);
            var update = Builders<Company>.Update.Set(x => x.Name, company.Name)
                .Set(x => x.Email, company.Email)
                .Set(x => x.Phone, company.Phone)
                .Set(x => x.GstNumber, company.GstNumber)
                .Set(x => x.Address, company.Address);
            return await _companies.UpdateOneAsync(filter, update) is { ModifiedCount: > 0 };
        }
        public async Task<bool> DeactivateAsync(string id)
        {
            var filter = Builders<Company>.Filter.Where(x => x.Id == id && x.IsActive);
            var update = Builders<Company>.Update.Set(x => x.IsActive, false).Set(x => x.UpdatedAt, DateTime.UtcNow);
            return await _companies.UpdateOneAsync(filter, update) is { ModifiedCount: > 0 };
        }

        public async Task<List<CompanyPaymentSettings>>GetPaymentSettingsAsync(string companyId)
        {
            var settings = await _companies
                .Find(x => x.Id == companyId && x.IsActive)
                .Project(x => x.PaymentSettings)
                .FirstOrDefaultAsync();

            return settings ?? new List<CompanyPaymentSettings>();
        }

        public async Task<bool> SavePaymentSettingsAsync(string companyId,CompanyPaymentSettings settings)
        {
            var filter = Builders<Company>.Filter;
            var existingFilter = filter.And(
                filter.Eq(x => x.Id, companyId),
                filter.Eq(x => x.IsActive, true),
                filter.ElemMatch(
                    x => x.PaymentSettings,
                    x => x.Currency == settings.Currency));
            var update = Builders<Company>.Update
                .Set("paymentSettings.$", settings)
                .Set(x => x.UpdatedAt, DateTime.UtcNow);
            var result = await _companies.UpdateOneAsync(
                existingFilter,
                update);
            if (result.MatchedCount > 0)
                return true;
            var insertFilter = filter.And(
                filter.Eq(x => x.Id, companyId),
                filter.Eq(x => x.IsActive, true),
                filter.Not(
                    filter.ElemMatch(
                        x => x.PaymentSettings,
                        x => x.Currency == settings.Currency)));
            var insertUpdate = Builders<Company>.Update
                .Push(x => x.PaymentSettings, settings)
                .Set(x => x.UpdatedAt, DateTime.UtcNow);
            var insertResult = await _companies.UpdateOneAsync(
                insertFilter,
                insertUpdate);

            if (insertResult.MatchedCount > 0)
                return true;

            var retryResult = await _companies.UpdateOneAsync(
                existingFilter,
                update);

            return retryResult.MatchedCount > 0;
        }
    }
}
