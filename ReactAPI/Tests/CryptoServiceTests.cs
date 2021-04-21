using System.Threading.Tasks;
using ReactAPI.Models;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests
{
    public class CryptoServiceTests
    {
        private readonly CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
        

        [Fact]
        public async Task TestGetCryptoByCryptoIdAsyncMethod()
        {
            await TestDataLoader.LoadTestCryptoDataAsync(test_context);
            await test_context.SaveChangesAsync();

            CryptoService cs = new CryptoService(test_context);

            string requiredCryptoId = "bitcoin";
            
            var cryptoFromService = await cs.GetCryptoByCryptoIdAsync(requiredCryptoId);
            Assert.Equal(requiredCryptoId, cryptoFromService.Id);
        }
        
        [Fact]
        public async Task TestGetAllCryptosAsyncMethod()
        {
            await TestDataLoader.LoadTestCryptoDataAsync(test_context);
            await test_context.SaveChangesAsync();

            CryptoService cs = new CryptoService(test_context);

            var allCryptosFromDb = await cs.GetAllCryptosAsync();
            Assert.Equal(3, allCryptosFromDb.Count);
            
            // Testing of expected and correct ordering - 1st record has rank 1 - 3rd record has rank 3
            Assert.Equal(1, allCryptosFromDb[0].MarketCapRank);
            Assert.Equal(3, allCryptosFromDb[2].MarketCapRank);
        }
    }
}