using BankopaGraphQL.models;
using Microsoft.EntityFrameworkCore;


namespace BankopaGraphQL.Data
{
    public class BankopaGraphQLDBContext : DbContext
    {
        public BankopaGraphQLDBContext(DbContextOptions<BankopaGraphQLDBContext> options) : base (options) { }

        public DbSet<Account> Accounts { get; set; } = null!;
        public DbSet<AccountType> AccountTypes  { get; set; } = null!;
        public DbSet<Brand> Brands { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Subcategory> Subcategories { get; set; } = null!;
        public DbSet<Currency> Currencies { get; set; } = null!;
        public DbSet<DrCr> DrCrs { get; set; } = null!;
        public DbSet<Ilem> Ilems { get; set; } = null!;
        public DbSet<Journal> Journals { get; set; } = null!;
        public DbSet<JournalPL> JournalPLs { get; set; } = null!;
        public DbSet<PoDetail> PoDetails { get; set; } = null!;
        public DbSet<POQ> POQs  { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<ProductAttribute> ProductAttributes { get; set; } = null!;
        public DbSet<ProductGroup> ProductGroups { get; set; } = null!;
        public DbSet<ProductProfile> ProductProfiles { get; set; } = null!;
        public DbSet<Supplier> Suppliers { get; set; } = null!;
        public DbSet<Title> Titles { get; set; } = null!;
        public DbSet<TransType> TransTypes { get; set; } = null!;
        public DbSet<Unit> Units { get; set; } = null!;
    }
}
