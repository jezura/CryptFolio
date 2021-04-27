using System;
using System.Threading.Tasks;
using ReactAPI.Models;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests
{
    public class HistoryPriceServiceTests
    {
        [Fact]
        public async Task TestGetAllHistoryPricesForCryptoIdOrderByCaptureDateAsyncMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            HistoryPriceService hps = new HistoryPriceService(test_context);
            
            string requiredCryptoId = "bitcoin";

            var historyPricesFromService =
                await hps.GetAllHistoryPricesForCryptoIdOrderByCaptureDateAsync(requiredCryptoId);
            
            // Testing off correct loading of all history price records for selected crypto
            Assert.Equal(3, historyPricesFromService.Count);
            Assert.Equal(requiredCryptoId, historyPricesFromService[0].Crypto.Id);
            
            // Testing of correct ordering from oldest date to newest
            Assert.True((historyPricesFromService[0].CaptureDate < historyPricesFromService[1].CaptureDate) && 
                        (historyPricesFromService[1].CaptureDate < historyPricesFromService[2].CaptureDate));
        }
        
        [Fact]
        public async Task TestGetAllHistoryPricesForCryptoIdOlderThanXDaysAsyncMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            HistoryPriceService hps = new HistoryPriceService(test_context);
            
            string requiredCryptoId = "ethereum";
            int days = 30;

            var historyPricesFromService =
                await hps.GetAllHistoryPricesForCryptoIdOlderThanXDaysAsync(requiredCryptoId, DateTime.Now, days);
            
            // Testing off correct loading of expected (older than 30 days) history price records for selected crypto
            Assert.Equal(3, historyPricesFromService.Count);
            Assert.Equal(requiredCryptoId, historyPricesFromService[0].Crypto.Id);
        }
        
        [Fact]
        public async Task TestGetDateTimeOfNewestHistoryPriceMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            HistoryPriceService hps = new HistoryPriceService(test_context);
            
            string requiredCryptoId = "bitcoin";

            var dateTimeFromService = hps.GetDateTimeOfNewestHistoryPrice(requiredCryptoId);
            
            // Testing if returned DateTime of newest history price record for selected crypto is correct
            Assert.True(dateTimeFromService != null);
            Assert.Equal(DateTime.Parse("2021-03-21 21:04:02.000"), dateTimeFromService);
        }
        
        [Fact]
        public async Task TestRemoveRangeAndAddMethods()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            HistoryPriceService hps = new HistoryPriceService(test_context);
            CryptoService cs = new CryptoService(test_context);

            await TestDataLoader.LoadCardanoTestCrypto(test_context);
            
            // load cardano crypto from DB
            var cardanoCrypto = cs.GetCryptoByCryptoIdAsync("cardano").Result;
            
            // Testing if there are no history price records for cardano before adding as expected
            Assert.Empty(hps.GetAllHistoryPricesForCryptoIdOrderByCaptureDateAsync(cardanoCrypto.Id).Result);

            // Adding new history price record for cardano crypto
            HistoryPrice newHp = new HistoryPrice()
            {
                Id = 100, CaptureDate = DateTime.Parse("2021-03-30 00:00:01.000"),
                Price = (float) 999.99, Crypto = cardanoCrypto
            };
            await hps.AddAsync(newHp);
            await hps.SaveChangesAsync();

            // Testing if count of history price records after new record added is equal to 1 as expected
            Assert.Single(hps.GetAllHistoryPricesForCryptoIdOrderByCaptureDateAsync(cardanoCrypto.Id).Result);

            // remove record for cardano
            hps.RemoveRange(hps.GetAllHistoryPricesForCryptoIdOrderByCaptureDateAsync(cardanoCrypto.Id).Result);
            await hps.SaveChangesAsync();
            
            // Testing if history price record for cardano was successfully removed as expected
            Assert.Empty(hps.GetAllHistoryPricesForCryptoIdOrderByCaptureDateAsync(cardanoCrypto.Id).Result);
        }
    }
}