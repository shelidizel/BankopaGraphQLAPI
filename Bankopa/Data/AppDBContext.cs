using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

public class AppDBContext : IdentityDbContext
    {
        public AppDBContext(DbContextOptions options) : base(options)
        {

        }
        public virtual DbSet<Account> Account { get; set; }
        public virtual DbSet<AccountType> AccountType { get; set; }
        public virtual DbSet<Journal> Journal { get; set; }
        public virtual DbSet<PoDetail> PoDetails { get; set; }
        public virtual DbSet<Unit> Units { get; set; }
        public virtual DbSet<Ilem> Ilem { get; set; }
        public virtual DbSet<JournalPL> JournalPL { get; set; }
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<ProductGroup> ProductGroups { get; set; }
        public virtual DbSet<ProductProfile> ProductProfiles { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Supplier> Suppliers { get; set; }
        public virtual DbSet<Currency> Currencies { get; set; }
        public virtual DbSet<TransType> TransType { get; set; }
        public virtual DbSet<DrCr> DrCr { get; set; }
        public virtual DbSet<Title> Title { get; set; }

}
