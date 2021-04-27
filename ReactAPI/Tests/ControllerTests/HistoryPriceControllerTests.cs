using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using ReactAPI.Controllers;
using ReactAPI.Models;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests
{
    public class HistoryPriceControllerTests
    {
        private IMemoryCache cache;
        
        // Test of endpoint => GET: api/HistoryPrice/bitcoin
        [Fact]
        public async Task TestGetGraphUnixByCryptoIdControllerEndpoint()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            HistoryPriceService hps = new HistoryPriceService(test_context);
            DataCachingService dcs = new DataCachingService(cache, hps);

            var controller = new HistoryPriceController(hps, cache, dcs);

            var resultFromController = await controller.GetGraphUnixByCryptoId("bitcoin");
            
            // Test if resulted object type from controller is same as expected (GraphUnix)
            Assert.IsType<GraphUnix>(resultFromController.Value);
            
            // Test if resulted graph data are for bitcoin crypto as expected
            Assert.Equal("bitcoin", resultFromController.Value.CryptoId);

            // Test of prices data expected format/type
            Assert.IsType<double[][]>(resultFromController.Value.Prices);
            
            // Test of correct array length
            Assert.Equal(3, resultFromController.Value.Prices.Length);
            
            // Test of correct array length
            Assert.Equal(2, resultFromController.Value.Prices[0].Length);
        }
        
        // Test of endpoint => GET: api/HistoryPrice/datetime/ethereum
        [Fact]
        public async Task TestGetGraphDateTimeByCryptoIdControllerEndpoint()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            HistoryPriceService hps = new HistoryPriceService(test_context);
            DataCachingService dcs = new DataCachingService(cache, hps);

            var controller = new HistoryPriceController(hps, cache, dcs);

            var resultFromController = await controller.GetGraphDateTimeByCryptoId("ethereum");
            
            // Test if resulted object type from controller is same as expected (GraphDateTime)
            Assert.IsType<GraphDateTime>(resultFromController.Value);
            
            // Test if resulted graph data are for ethereum crypto as expected
            Assert.Equal("ethereum", resultFromController.Value.CryptoId);

            // Test of prices data expected format/type
            Assert.IsType<float[]>(resultFromController.Value.Prices);
            
            // Test of correct array length
            Assert.Equal(3, resultFromController.Value.Prices.Length);
            
            // Test of DateTimes data expected format/type
            Assert.IsType<DateTime[]>(resultFromController.Value.DateTimes);
            
            // Test of correct array length
            Assert.Equal(3, resultFromController.Value.DateTimes.Length);
        }
    }
}