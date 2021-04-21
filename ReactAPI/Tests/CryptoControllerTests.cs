using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Controllers;
using ReactAPI.Models;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests
{
    public class CryptoControllerTests
    {

        [Fact]
        public void Test1()
        {
            Assert.False(false);
        }
        
        [Fact]
        public async Task TestGetCryptoByCryptoIdAsyncMethod()
        {
            var test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            
            await test_context.Cryptos.AddAsync(new Crypto()
                {
                    Id = "bitcoin", Ath = 12121.1, Image = "https://somedomain.com/image/imagepath",
                    Name = "Bitcoin", Symbol = "BTC", CirculatingSupply = 11.001, TotalSupply = 121.11,
                    CurrentPrice = 57269.120, LastUpdated = DateTime.Now.AddDays(-2), MarketCap = 1234567000, 
                    MarketCapRank = 1, PriceChange24H = 959.070, PriceChangePercentage24H = 0.05
                });
            await test_context.SaveChangesAsync();

            CryptoService cs = new CryptoService(test_context);
            FavoriteCryptoService fcs = new FavoriteCryptoService(test_context);
            UserService us = new UserService(test_context);
            
            var crypto = await cs.GetCryptoByCryptoIdAsync("bitcoin");

            var controller = new CryptoController(cs, fcs, us);

            var resultFromController = await controller.GetCryptoByCryptoId("bitcoin");
            
            Assert.Equal("bitcoin", crypto.Id);
            Assert.Equal("bitcoin", resultFromController.Value.Id);
        }
    }
}