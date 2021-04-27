using System;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;

namespace ReactAPI.Tests
{
    public static class InMemoryTestDatabase
    {
        public static CryptoDbContext GetInMemoryTestDbContext()
        {
            string randomDbName = Guid.NewGuid().ToString();
            // Create In Memory Database
            var options = new DbContextOptionsBuilder<CryptoDbContext>()
                .UseInMemoryDatabase(databaseName: randomDbName)
                .Options;
            

            CryptoDbContext context = new CryptoDbContext(options);
            context.Database.EnsureDeleted();
            return context;

        }
    }
}