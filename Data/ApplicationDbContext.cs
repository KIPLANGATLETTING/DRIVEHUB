using DriveHub.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DriveHub.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<AdminSetting> AdminSettings { get; set; }
        public DbSet<CarImage> CarImages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure CarImage relationship
            builder.Entity<CarImage>()
                .HasOne(ci => ci.Car)
                .WithMany(c => c.CarImages)
                .HasForeignKey(ci => ci.CarId);

            // Configure Transaction relationships
            builder.Entity<Transaction>()
                .HasOne(t => t.Car)
                .WithMany()
                .HasForeignKey(t => t.CarId);

            builder.Entity<Transaction>()
                .HasOne(t => t.Customer)
                .WithMany()
                .HasForeignKey(t => t.CustomerId);

            // Fix decimal precision for Price in Car
            builder.Entity<Car>()
                .Property(c => c.Price)
                .HasPrecision(18, 2);

            // Fix decimal precision for TotalAmount in Transaction
            builder.Entity<Transaction>()
                .Property(t => t.TotalAmount)
                .HasPrecision(18, 2);
        }
    }
}