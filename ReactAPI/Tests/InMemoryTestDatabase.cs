using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;

namespace ReactAPI.Tests
{
    public static class InMemoryTestDatabase
    {
        public static CryptoDbContext GetInMemoryTestDbContext()
        {
            //Create In Memory Database
            var options = new DbContextOptionsBuilder<CryptoDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            return new CryptoDbContext(options);
        }
    }
}