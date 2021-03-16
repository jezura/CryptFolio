using Microsoft.EntityFrameworkCore;

namespace ReactAPI.models
{
    public class CryptoDbContext:DbContext
    {
        public CryptoDbContext(DbContextOptions<CryptoDbContext> options):base(options)
        {
        }

        public DbSet<ActualPrice> ActualPrices { get; set; }
        public DbSet<HistoryPrice> HistoryPrices { get; set; }

    }
}