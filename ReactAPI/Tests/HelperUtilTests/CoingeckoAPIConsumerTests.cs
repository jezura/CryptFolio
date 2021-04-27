using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using ReactAPI.Helper;
using ReactAPI.Models;
using Xunit;

namespace ReactAPI.Tests
{
    public class CoingeckoAPIConsumerTests
    {

        [Fact]
        public async Task TestGetActualCryptoDataFromCoingeckoApiProvider()
        {
            CoingeckoAPIConsumer consumer = new CoingeckoAPIConsumer();
            HttpClient client = consumer.Initial();
            
            HttpResponseMessage response = await client.GetAsync(
                "coins/markets?vs_currency=usd&order=market_cap_desc&" +
                "per_page=200&page=1&sparkline=false&price_change_percentage=24h");
            
            // Tests if HTTP response from COINGECKO API results with Success status code
            Assert.True(response.IsSuccessStatusCode);
            
            // Tests if response content is not empty
            Assert.True(response.Content.ReadAsStreamAsync().Result.Length > 0);
            
            var results = response.Content.ReadAsStringAsync().Result;
            JArray jsonArray = JArray.Parse(results);
            
            // Tests if JArray contains 200 crypto objects as expected
            Assert.Equal(200,jsonArray.Count);
        }
        
        [Fact]
        public async Task TestGetActualHistoryPriceGraphDataFromCoingeckoApiProvider()
        {
            CoingeckoAPIConsumer consumer = new CoingeckoAPIConsumer();
            HttpClient client = consumer.Initial();
            
            HttpResponseMessage response =
                await client.GetAsync("coins/bitcoin/market_chart?vs_currency=usd&days=30&interval=hourly");
            
            // Tests if HTTP response from COINGECKO API results with Success status code
            Assert.True(response.IsSuccessStatusCode);
            
            // Tests if response content is not empty
            Assert.True(response.Content.ReadAsStreamAsync().Result.Length > 0);
            
            var results = response.Content.ReadAsStringAsync().Result;
            JObject jsonObject = JObject.Parse(results);
            JArray jsonArray = (JArray) jsonObject["prices"];
            
            // Tests if JArray contains expected number oh history price records (30 days x 24 hours)
            Assert.InRange(jsonArray.Count, 710, 730);
        }
    }
}