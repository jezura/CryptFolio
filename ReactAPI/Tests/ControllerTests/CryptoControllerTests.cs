using System.Linq;
using System.Threading.Tasks;
using ReactAPI.Controllers;
using ReactAPI.Models;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests
{
    public class CryptoControllerTests
    {
        
        // Test of endpoint => GET: api/Crypto/{cryptoId}
        [Fact]
        public async Task TestGetCryptoByCryptoIdControllerEndpoint()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            CryptoService cs = new CryptoService(test_context);
            FavoriteCryptoService fcs = new FavoriteCryptoService(test_context);
            UserService us = new UserService(test_context);
            
            var crypto = await cs.GetCryptoByCryptoIdAsync("bitcoin");

            var controller = new CryptoController(cs, fcs, us);

            var resultFromController = await controller.GetCryptoByCryptoId("bitcoin");
            
            // Test if resulted crypto from controller is same as expected (bitcoin)
            Assert.Equal("bitcoin", crypto.Id);
            Assert.Equal("bitcoin", resultFromController.Value.Id);
        }
        
        // Test of endpoint => GET: api/Crypto
        [Fact]
        public async Task TestGetAllCryptosControllerEndpoint()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            CryptoService cs = new CryptoService(test_context);
            FavoriteCryptoService fcs = new FavoriteCryptoService(test_context);
            UserService us = new UserService(test_context);
            
            var controller = new CryptoController(cs, fcs, us);

            var resultFromController = await controller.GetAllCryptos();
            
            // Testing of correct loading all cryptos using service
            Assert.Equal(3, resultFromController.Value.Count());
            
            // Testing of expected and correct ordering - 1st record has rank 1 - 3rd record has rank 3
            Assert.Equal(1, resultFromController.Value.First().MarketCapRank);
            Assert.Equal(3, resultFromController.Value.Last().MarketCapRank);
        }
    }
}