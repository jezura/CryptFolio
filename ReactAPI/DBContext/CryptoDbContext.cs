using Microsoft.EntityFrameworkCore;
using ReactAPI.Models.Auth;

namespace ReactAPI.Models
{
    public class CryptoDbContext:DbContext
    {
        public CryptoDbContext(DbContextOptions<CryptoDbContext> options):base(options)
        {}

        public DbSet<Crypto> Cryptos { get; set; }
        public DbSet<HistoryPrice> HistoryPrices { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Portfolio> Portfolios { get; set; }
        public DbSet<User> Users { get; set; }
        
        public DbSet<UserFavoriteCrypto> UserFavoriteCryptos { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => new { u.Email })
                .IsUnique();
            
            modelBuilder.Entity<User>()
                .HasIndex(u => new { u.Username })
                .IsUnique();
            
            modelBuilder.Entity<Crypto>()
                .HasIndex(c => new { c.Id })
                .IsUnique();
            
            modelBuilder.Entity<Transaction>()
                .HasIndex(t => new { t.Id })
                .IsUnique();
            
            modelBuilder.Entity<Portfolio>()
                .HasIndex(p => new { p.Id })
                .IsUnique();
            
            modelBuilder.Entity<UserFavoriteCrypto>()
                .HasKey(ufc => new { ufc.UserId, ufc.CryptoId });  
            modelBuilder.Entity<UserFavoriteCrypto>()
                .HasOne(ufc => ufc.User)
                .WithMany(u => u.UserFavoriteCryptos)
                .HasForeignKey(ufc => ufc.UserId);  
            modelBuilder.Entity<UserFavoriteCrypto>()
                .HasOne(ufc => ufc.Crypto)
                .WithMany(c => c.UserFavoriteCryptos)
                .HasForeignKey(ufc => ufc.CryptoId);
        }

    }
}