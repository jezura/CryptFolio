using System;
using System.Threading.Tasks;
using ReactAPI.Models;

namespace ReactAPI.Tests
{
    public static class TestDataLoader
    {
        public static async Task LoadTestCryptoDataAsync(CryptoDbContext test_context)
        {
            Crypto testCrypto1 = new Crypto()
            {
                Id = "bitcoin", Ath = 12121.1, Image = "https://somedomain.com/image/imagepath1",
                Name = "Bitcoin", Symbol = "BTC", CirculatingSupply = 11.001, TotalSupply = 121.11,
                CurrentPrice = 57269.120, LastUpdated = DateTime.Now.AddDays(-2), MarketCap = 1234567000,
                MarketCapRank = 1, PriceChange24H = 959.070, PriceChangePercentage24H = 0.05
            };
            await test_context.Cryptos.AddAsync(testCrypto1);
            
            Crypto testCrypto2 = new Crypto()
            {
                Id = "ethereum", Ath = 1212.2, Image = "https://somedomain.com/image/imagepath2",
                Name = "Ethereum", Symbol = "ETH", CirculatingSupply = 10.081, TotalSupply = 111.12,
                CurrentPrice = 2109.12, LastUpdated = DateTime.Now.AddDays(-3), MarketCap = 2345670,
                MarketCapRank = 2, PriceChange24H = 99.070, PriceChangePercentage24H = 0.75
            };
            await test_context.Cryptos.AddAsync(testCrypto2);
            
            Crypto testCrypto3 = new Crypto()
            {
                Id = "ripple", Ath = 321.2, Image = "https://somedomain.com/image/imagepath3",
                Name = "Ripple", Symbol = "XRP", CirculatingSupply = 7.15, TotalSupply = 81.32,
                CurrentPrice = 1.256, LastUpdated = DateTime.Now.AddDays(-2), MarketCap = 23445,
                MarketCapRank = 3, PriceChange24H = 0.170, PriceChangePercentage24H = 1.35
            };
            await test_context.Cryptos.AddAsync(testCrypto3);
        }
    }
}