using System.Data.Entity;
using MagezaPMS.Models;

namespace MagezaPMS.DAL
{
    /// <summary>
    /// EF6 Code-First DbContext pointed at MySQL via MySql.Data.EntityFramework.
    /// Connection string "MagezaPMSContext" lives in Web.config.
    /// Database.SetInitializer is set to NULL because the schema is created
    /// by Database/MagezaPMS_Schema.sql (run that script first).
    /// </summary>
    public class MagezaDbContext : DbContext
    {
        public MagezaDbContext() : base("name=MagezaPMSContext")
        {
            Database.SetInitializer<MagezaDbContext>(null);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
        public DbSet<DriverLocation> DriverLocations { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderItem>()
                .Property(o => o.LineTotal)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(10, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}
