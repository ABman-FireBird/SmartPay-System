using Microsoft.EntityFrameworkCore;

namespace SmartPayAPI.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Beneficiary> Beneficiaries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Set MobileNumber as alternate key
            modelBuilder.Entity<User>()
                .HasAlternateKey(u => u.MobileNumber);

            // Map foreign keys using MobileNumber
            modelBuilder.Entity<Transaction>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(t => t.SenderMobile)
                .HasPrincipalKey(u => u.MobileNumber)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Transaction>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(t => t.ReceiverMobile)
                .HasPrincipalKey(u => u.MobileNumber)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Beneficiary>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(b => b.OwnerMobile)
                .HasPrincipalKey(u => u.MobileNumber)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Beneficiary>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(b => b.BeneficiaryMobile)
                .HasPrincipalKey(u => u.MobileNumber)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
