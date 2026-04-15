using BankopaGraphQL.Data;
using BankopaGraphQL.models;
using Microsoft.EntityFrameworkCore;

namespace BankopaGraphQL.GraphQL
{
    public class Query
    {
        public IQueryable<Brand> GetBrands([Service] BankopaGraphQLDBContext dbContext) => dbContext.Brands.Include(b => b.Subcategory);
        public async Task<Brand?> GetBrandById(int id, [Service] BankopaGraphQLDBContext dbContext)
        {
            return await dbContext.Brands
                .Include(b => b.Subcategory)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public IQueryable<Journal> GetJournals([Service] BankopaGraphQLDBContext dbContext) => dbContext.Journals.Include(j => j.POCurrency).Include(b => b.BaseCurrency).Include(d => d.Account).Include(d => d.PoDetails).Include(d => d.JournalPL);

        public IQueryable<Currency> GetCurrencies([Service] BankopaGraphQLDBContext dbContext) => dbContext.Currencies;
        public IQueryable<Product> GetProducts([Service] BankopaGraphQLDBContext dbContext) => dbContext.Products.Include(p => p.Brands).Include(p => p.Units).Include(p => p.Categories).Include(p => p.ProductGroups);
        public IQueryable<Supplier> GetSuppliers([Service] BankopaGraphQLDBContext dbContext) => dbContext.Suppliers.Include(s => s.Account);
        public IQueryable<Account> GetAccounts([Service] BankopaGraphQLDBContext dbContext) => dbContext.Accounts;
        public IQueryable<TransType> GetTranstypes([Service] BankopaGraphQLDBContext dbContext) => dbContext.TransTypes;
        public IQueryable<Unit> GetUnits([Service] BankopaGraphQLDBContext dbContext) => dbContext.Units;

        public async Task<Journal?> GetJournalById(int id, [Service] BankopaGraphQLDBContext dbContext)
        {
            return await dbContext.Journals
                .Include(j => j.POCurrency)
                .Include(b => b.BaseCurrency)
                .Include(d => d.Account)
                .Include(d => d.PoDetails)
                .Include(d => d.JournalPL)
                .FirstOrDefaultAsync(x => x.Id == id);
        }


    }
}
