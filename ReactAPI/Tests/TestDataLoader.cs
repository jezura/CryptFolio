using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;
using ReactAPI.Models.Auth;
using ReactAPI.Services;

namespace ReactAPI.Tests
{
    public static class TestDataLoader
    {
        // Static method will load needed test data to InMemory database
        public static async Task LoadTestData(CryptoDbContext test_context)
        {
            // --- CRYPTO --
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

            
            // --- HISTORY PRICE --
            HistoryPrice testHp1 = new HistoryPrice()
            {
                Id = 1, CaptureDate = DateTime.Parse("2021-03-21 18:04:50.000"),
                Price = (float) 57544.73, Crypto = testCrypto1
            };
            await test_context.HistoryPrices.AddAsync(testHp1);
            
            HistoryPrice testHp2 = new HistoryPrice()
            {
                Id = 2, CaptureDate = DateTime.Parse("2021-03-21 19:14:43.000"),
                Price = (float) 57519.94, Crypto = testCrypto1
            };
            await test_context.HistoryPrices.AddAsync(testHp2);
            
            HistoryPrice testHp3 = new HistoryPrice()
            {
                Id = 3, CaptureDate = DateTime.Parse("2021-03-21 21:04:02.000"),
                Price = (float) 57721.71, Crypto = testCrypto1
            };
            await test_context.HistoryPrices.AddAsync(testHp3);
            
            HistoryPrice testHp4 = new HistoryPrice()
            {
                Id = 4, CaptureDate = DateTime.Parse("2021-03-21 18:03:05.000"),
                Price = (float) 1789.701, Crypto = testCrypto2
            };
            await test_context.HistoryPrices.AddAsync(testHp4);
            
            HistoryPrice testHp5 = new HistoryPrice()
            {
                Id = 5, CaptureDate = DateTime.Parse("2021-03-21 19:14:58.000"),
                Price = (float) 1794.883, Crypto = testCrypto2
            };
            await test_context.HistoryPrices.AddAsync(testHp5);
            
            HistoryPrice testHp6 = new HistoryPrice()
            {
                Id = 6, CaptureDate = DateTime.Parse("2021-03-21 20:07:38.000"),
                Price = (float) 1803.465, Crypto = testCrypto2
            };
            await test_context.HistoryPrices.AddAsync(testHp6);
            
            
            // --- USER --
            User user1 = new User()
            {
                Id = 1, Created = DateTime.Now.AddHours(-1), Email = "user1@email.com",
                RefreshToken = "dbedbwkbwcw5c4wc5wecwcw5c1ewcwc51cwcwc.ec5w4c", 
                RefreshTokenExpiryTime = DateTime.Now.AddMinutes(30),
                Username = "user1", Password = "ddedn!!nddnjbddnjbxxxxdxxxddxxx", Salt = "ddcdc1d5cdcd5c1dc5d1c1"
            };
            await test_context.AddAsync(user1);
            
            User user2 = new User()
            {
                Id = 2, Created = DateTime.Now.AddHours(-1), Email = "user2@email.com",
                RefreshToken = "dbedbweeeedw5c4wc5wecwcw5c1ewcwc51cwcwc.ec5w4c", 
                RefreshTokenExpiryTime = DateTime.Now.AddMinutes(30),
                Username = "user2", Password = "ddedn!!ndd878787dddjbxxxxd.484xxx", Salt = "12ggg121g121ewfrwewe"
            };
            await test_context.AddAsync(user2);

            
            // --- TRANSACTION --
            Transaction testTransaction1 = new Transaction()
            {
                Id = 1, Action = "Buy", Amount = 1, CryptoId = testCrypto1.Id, Date = DateTime.Now.AddDays(-1),
                PriceAtDatePerCoin = 55000, UserId = user1.Id
            };
            await test_context.AddAsync(testTransaction1);
            
            Transaction testTransaction2 = new Transaction()
            {
                Id = 2, Action = "Buy", Amount = 100, CryptoId = testCrypto2.Id, Date = DateTime.Now.AddDays(-2),
                PriceAtDatePerCoin = 2100, UserId = user1.Id
            };
            await test_context.AddAsync(testTransaction2);
            
            Transaction testTransaction3 = new Transaction()
            {
                Id = 3, Action = "Sold", Amount = 200, CryptoId = testCrypto2.Id, Date = DateTime.Now.AddDays(-3),
                PriceAtDatePerCoin = 2200, UserId = user2.Id
            };
            await test_context.AddAsync(testTransaction3);
            

            // --- USER FAVORITE CRYPTO --
            UserFavoriteCrypto testUfc1 = new UserFavoriteCrypto()
            {
                User = user1, Crypto = testCrypto1
            };
            await test_context.AddAsync(testUfc1);
            
            UserFavoriteCrypto testUfc2 = new UserFavoriteCrypto()
            {
                User = user1, Crypto = testCrypto2
            };
            await test_context.AddAsync(testUfc2);
            
            
            // --- PORTFOLIO STATUS --
            Portfolio testStatus1 = new Portfolio()
            {
                Id = 1, User = user1, TotalValue = 150000, CalculationDate = DateTime.Now
            };
            await test_context.Portfolios.AddAsync(testStatus1);
            
            Portfolio testStatus2 = new Portfolio()
            {
                Id = 2, User = user1, TotalValue = 140000, CalculationDate = DateTime.Now.AddHours(-4)
            };
            await test_context.Portfolios.AddAsync(testStatus2);
            
            Portfolio testStatus3 = new Portfolio()
            {
                Id = 3, User = user1, TotalValue = 130000, CalculationDate = DateTime.Now.AddHours(-8)
            };
            await test_context.Portfolios.AddAsync(testStatus3);
            
            
            await test_context.SaveChangesAsync();
        }
        
        // Static method will load needed test data to InMemory database
        public static async Task LoadCardanoTestCrypto(CryptoDbContext test_context)
        {
            Crypto cardanoCrypto = new Crypto()
            {
                Id = "cardano", Ath = 12121.1, Image = "https://somedomain.com/image/imagepath1",
                Name = "Cardano", Symbol = "ADA", CirculatingSupply = 11.001, TotalSupply = 121.11,
                CurrentPrice = 1.259, LastUpdated = DateTime.Now.AddDays(-1), MarketCap = 1234,
                MarketCapRank = 20, PriceChange24H = 0.012, PriceChangePercentage24H = 0.03
            };
            await test_context.Cryptos.AddAsync(cardanoCrypto);
            
            await test_context.SaveChangesAsync();
        }
    }
}