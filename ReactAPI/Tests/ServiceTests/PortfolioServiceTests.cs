using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ReactAPI.Models;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests
{
    public class PortfolioServiceTests
    {
        [Fact]
        public async Task TestGetAllPortfolioStatsByUserAsyncMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);

            PortfolioService ps = new PortfolioService(test_context);
            UserService us = new UserService(test_context);

            var user1 = await us.GetUserByUsernameAsync("user1");

            List<Portfolio> portfolioStatsFromService = await ps.GetAllPortfolioStatsByUserAsync(user1);

            // Tests if all portfolio statuses for user1 from service equals to expected count of 3
            Assert.Equal(3, portfolioStatsFromService.Count);

            // Testing of correct ordering from oldest calculation date to newest
            Assert.True((portfolioStatsFromService[0].CalculationDate < portfolioStatsFromService[1].CalculationDate) && 
                        (portfolioStatsFromService[1].CalculationDate < portfolioStatsFromService[2].CalculationDate));
        }
        
        [Fact]
        public async Task TestHasUserPortfolioHistoryMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);

            PortfolioService ps = new PortfolioService(test_context);
            UserService us = new UserService(test_context);

            var user1 = await us.GetUserByUsernameAsync("user1");
            var user2 = await us.GetUserByUsernameAsync("user2");

            // Tests if user1 has portfolio statuses and user2 has not as expected
            Assert.True(await ps.HasUserPortfolioHistory(user1));
            Assert.False(await ps.HasUserPortfolioHistory(user2));
        }
        
        [Fact]
        public async Task TestCreateNewUserPortfolio30DaysHistoryMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);

            PortfolioService ps = new PortfolioService(test_context);
            UserService us = new UserService(test_context);

            var user2 = await us.GetUserByUsernameAsync("user2");
            
            List<Portfolio> portfolioStatsFromServiceBefore = await ps.GetAllPortfolioStatsByUserAsync(user2);

            // Tests if portfolio statuses for user2 are empty as expected
            Assert.Empty(portfolioStatsFromServiceBefore);

            await ps.CreateNewUserPortfolio30DaysHistory(user2);
            
            List<Portfolio> portfolioStatsFromServiceAfter = await ps.GetAllPortfolioStatsByUserAsync(user2);

            // Tests if portfolio statuses for user2 after creating equals to expected count range
            // for 30 days x 6 records per day
            Assert.InRange(portfolioStatsFromServiceAfter.Count, 178, 182);
        }
        
        [Fact]
        public async Task TestSavePortfolioStatusAsyncMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);

            PortfolioService ps = new PortfolioService(test_context);
            UserService us = new UserService(test_context);

            var user2 = await us.GetUserByUsernameAsync("user2");

            // Tests if user2 has not portfolio statuses as expected before adding
            Assert.False(await ps.HasUserPortfolioHistory(user2));
            
            Portfolio newStatus = new Portfolio()
            {
                Id = 4, User = user2, TotalValue = 100000, CalculationDate = DateTime.Now
            };
            await ps.SavePortfolioStatusAsync(newStatus);
            
            // Tests if user2 has portfolio statuses as expected after adding
            Assert.True(await ps.HasUserPortfolioHistory(user2));
        }
    }
}