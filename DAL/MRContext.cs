using DAL.Enities;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class MRContext : DbContext
    {
		private DbSet<DeletedRecord> removedRecords;

		public MRContext(DbContextOptions<MRContext> options)
            : base(options)
        { }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<POMain> POMains { get; set; }
        public DbSet<PODetail> PODetails { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<SalesMain> SalesMains { get; set; }
        public DbSet<SalesDetail> SalesDetails { get; set; }   // SalesDetail is entity and SalesDetails is table name in database.

        public DbSet<ProductQuantity> ProductQuantity { get; set; }
		public DbSet<DailyExpenses> DailyExpenses { get; set; }
        public DbSet<CustomerKata> CustomerKatas { get; set; }
        public DbSet<DeletedRecord>DeletedRecords { get; set; }

        public DbSet<SalesReport> SalesReport { get; set; }
        public DbSet<PurchaseReport> PurchaseReports { get; set; }
       



		protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships
            modelBuilder.Entity<POMain>()
                .HasMany(p => p.PODetails)
                .WithOne(d => d.POMain)
                .HasForeignKey(d => d.POMainId);

            modelBuilder.Entity<SalesMain>()
                .HasMany(s => s.SalesDetails)
                .WithOne(d => d.SalesMain)
                .HasForeignKey(d => d.SaleMainId);

            modelBuilder.Entity<ProductQuantity>()
        .Property(p => p.Price)
        .HasColumnType("decimal(18, 2)");

			modelBuilder.Entity<CustomerKata>()
				.Property(c => c.OrderAmount)
				.HasColumnType("decimal(18, 2)");

			modelBuilder.Entity<CustomerKata>()
				.Property(c => c.TotalSalePrice)
				.HasColumnType("decimal(18, 2)");
		}
	}
}
