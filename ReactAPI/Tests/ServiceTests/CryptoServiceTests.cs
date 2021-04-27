using System.Threading.Tasks;
using ReactAPI.Models;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests
{
    public class CryptoServiceTests
    {

        [Fact]
        public async Task TestGetCryptoByCryptoIdAsyncMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
                
            CryptoService cs = new CryptoService(test_context);

            string requiredCryptoId = "bitcoin";
            
            var cryptoFromService = await cs.GetCryptoByCryptoIdAsync(requiredCryptoId);
            
            // Testing if returned crypto will be same as expected
            Assert.Equal(requiredCryptoId, cryptoFromService.Id);
        }
        
        [Fact]
        public async Task TestGetAllCryptosAsyncMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
                
            CryptoService cs = new CryptoService(test_context);

            var allCryptosFromDb = await cs.GetAllCryptosAsync();
            
            // Testing of correct loading all cryptos using service
            Assert.Equal(3, allCryptosFromDb.Count);
            
            // Testing of expected and correct ordering - 1st record has rank 1 - 3rd record has rank 3
            Assert.Equal(1, allCryptosFromDb[0].MarketCapRank);
            Assert.Equal(3, allCryptosFromDb[2].MarketCapRank);
        }
    }
}