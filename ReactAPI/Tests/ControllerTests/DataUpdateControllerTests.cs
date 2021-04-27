using ReactAPI.Models;

namespace ReactAPI.Tests
{
    public class DataUpdateControllerTests
    {
        private readonly CryptoDbContext test_context;
        
        public DataUpdateControllerTests()
        {
            test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            test_context.Database.EnsureDeleted();
            test_context.Database.EnsureCreated();
        }

       /*// Test of endpoint => GET: api/DataUpdate/Cryptos
        [Fact]
        public async Task TestUpdateAllCryptoDataControllerEndpoint()
        {
            CryptoService cs = new CryptoService(test_context);
            HistoryPriceService hps = new HistoryPriceService(test_context);
            UserService us = new UserService(test_context);
            TransactionService ts = new TransactionService(test_context);
            PortfolioService ps = new PortfolioService(test_context);
            
            var controller = new DataUpdateController(cs, hps, us, ts, ps);
        }*/
    }
}