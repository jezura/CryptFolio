using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using ReactAPI.Models;
using ReactAPI.Services;
using ReactAPI.Utils;
using Xunit;

namespace ReactAPI.Tests
{
    public class DataCachingServiceTests
    {
        private IMemoryCache _memoryCache;

        public DataCachingServiceTests()
        {
            _memoryCache = new MemoryCache(new MemoryCacheOptions());
        }

        [Fact]
        public async Task TestUpdateCachedHistoryGraphDatetimeMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            HistoryPriceService hps = new HistoryPriceService(test_context);
            DataCachingService dcs = new DataCachingService(_memoryCache, hps);
            
            // Tests that there is no saved HistoryGraphDatetime IN IMemoryCache as expected
            Assert.False(_memoryCache.TryGetValue("HistoryGraphDatetime", out List<GraphDateTime> graphUnixList1));
            Assert.Null(graphUnixList1);
            
            // DO CACHING
            await dcs.UpdateCachedHistoryGraphDatetime();

            // Tests that there is saved HistoryGraphDatetime IN IMemoryCache as expected after method ran
            Assert.True(_memoryCache.TryGetValue("HistoryGraphDatetime", out List<GraphDateTime> graphUnixList2));
            Assert.NotEmpty(graphUnixList2);
            
            // DELETE FROM CACHE
            _memoryCache.Remove("HistoryGraphDatetime");
            
            // Tests that there is no saved HistoryGraphDatetime IN IMemoryCache as expected after deleting
            Assert.False(_memoryCache.TryGetValue("HistoryGraphDatetime", out List<GraphDateTime> graphUnixList3));
            Assert.Null(graphUnixList3);
        }
    }
}