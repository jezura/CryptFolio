using System.Threading.Tasks;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests
{
    public class CryptoServiceTests
    {

        [Fact]
        public async Task TestGetCryptoByCryptoIdAsyncMethod() {
            var ctx = InMemoryTestDatabase.CreateNewUniqueCtx();
            await TestDataLoader.LoadTestCryptoDataAsync(ctx);
            await ctx.SaveChangesAsync();

            CryptoService cs = new CryptoService(ctx);

            string requiredCryptoId = "bitcoin";
            
            var cryptoFromService = await cs.GetCryptoByCryptoIdAsync(requiredCryptoId);
            Assert.Equal(requiredCryptoId, cryptoFromService.Id);
        }
        
        [Fact]
        public async Task TestGetAllCryptosAsyncMethod()
        {
            var ctx = InMemoryTestDatabase.CreateNewUniqueCtx();
            await TestDataLoader.LoadTestCryptoDataAsync(ctx);
            await ctx.SaveChangesAsync();

            CryptoService cs = new CryptoService(ctx);

            var allCryptosFromDb = await cs.GetAllCryptosAsync();
            Assert.Equal(3, allCryptosFromDb.Count);
            
            // Testing of expected and correct ordering - 1st record has rank 1 - 3rd record has rank 3
            Assert.Equal(1, allCryptosFromDb[0].MarketCapRank);
            Assert.Equal(3, allCryptosFromDb[2].MarketCapRank);
        }
    }
}