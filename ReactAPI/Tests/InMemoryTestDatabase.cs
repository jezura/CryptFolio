using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReactAPI.Models;

namespace ReactAPI.Tests
{
    public static class InMemoryTestDatabase
    {
        //TODO unused -> ready to delete (Jardo?)
        public static CryptoDbContext GetInMemoryTestDbContext()
        {
            //Create In Memory Database
            var options = new DbContextOptionsBuilder<CryptoDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            return new CryptoDbContext(options);
        }
        
        //Creates unique context that is not shared between async. run tests
        //(data are stored to its own db for each new context created with this method)
        public static CryptoDbContext CreateNewUniqueCtx()
        {
            // Create a fresh service provider, and therefore a fresh 
            // InMemory database instance.
            var serviceProvider = new ServiceCollection()
                .AddEntityFrameworkInMemoryDatabase()
                .BuildServiceProvider();

            // Create a new options instance telling the context to use an
            // InMemory database and the new service provider.
            var builder = new DbContextOptionsBuilder<CryptoDbContext>()
                .UseInMemoryDatabase("Test")
                .UseInternalServiceProvider(serviceProvider);

            return new CryptoDbContext(builder.Options);
        }
    }
}