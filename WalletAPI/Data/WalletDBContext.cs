using Microsoft.EntityFrameworkCore;
using WalletAPI.Models;

namespace WalletAPI.Data
{
    public class WalletDbContext : DbContext
    {
        public WalletDbContext(DbContextOptions<WalletDbContext> options)
            : base(options)
        {
        }

        public DbSet<Wallet> Wallets { get; set; }

        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Wallet>()
                .HasIndex(w => w.Email)
                .IsUnique();

            modelBuilder.Entity<Wallet>()
                .HasIndex(w => w.Mobile)
                .IsUnique();

            modelBuilder.Entity<Transaction>()
                .HasIndex(t => t.ReferenceId)
                .IsUnique();
        }
    }
}