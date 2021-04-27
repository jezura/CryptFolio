using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ReactAPI.Models;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests
{
    public class TransactionServiceTests
    {
        [Fact]
        public async Task TestGetAllTransactionsAsyncMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            TransactionService ts = new TransactionService(test_context);
            List<Transaction> transactionsFromService = await ts.GetAllTransactionsAsync();

            // Tests if all transactions from service equals to expected count of 3
            Assert.Equal(3, transactionsFromService.Count);
        }
        
        [Fact]
        public async Task TestGetAllTransactionsByUserAsyncMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            TransactionService ts = new TransactionService(test_context);
            UserService us = new UserService(test_context);
            var user1 = await us.GetUserByUsernameAsync("user1");

            List<Transaction> transactionsFromServiceUser1 = await ts.GetAllTransactionsByUserAsync(user1);

            // Tests if transactions from service for user1 equals to expected count of 2
            Assert.Equal(2, transactionsFromServiceUser1.Count);
            
            var user2 = await us.GetUserByUsernameAsync("user2");

            List<Transaction> transactionsFromServiceUser2 = await ts.GetAllTransactionsByUserAsync(user2);

            // Tests if there is only one transaction for user2 as expected and tests if Action and CryptoId is correct
            Assert.Single(transactionsFromServiceUser2);
            Assert.Equal("Sold",transactionsFromServiceUser2[0].Action);
            Assert.Equal("ethereum", transactionsFromServiceUser2[0].CryptoId);
        }
        
        [Fact]
        public async Task TestVerifyTransactionDateMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            TransactionService ts = new TransactionService(test_context);
            DateTime transDateToVerify1 = DateTime.Now.AddDays(-2);

            bool isOk1 = ts.VerifyTransactionDate(transDateToVerify1);
            
            // Tests if transDateToVerify1 is OK (not older than 30 days) as expected
            Assert.True(isOk1);
            
            DateTime transDateToVerify2 = DateTime.Now.AddDays(-30).AddHours(-10);

            bool isOk2 = ts.VerifyTransactionDate(transDateToVerify2);
            
            // Tests if transDateToVerify2 is not OK (it is older than 30 days)
            Assert.False(isOk2);
        }
        
        [Fact]
        public async Task TestSaveTransactionAsyncMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            TransactionService ts = new TransactionService(test_context);
            UserService us = new UserService(test_context);
            CryptoService cs = new CryptoService(test_context);
            
            List<Transaction> transactionsFromServiceBefore = await ts.GetAllTransactionsAsync();
            
            // Tests if count of all transactions before adding is 3 as expected
            Assert.Equal(3, transactionsFromServiceBefore.Count);

            var user2 = await us.GetUserByUsernameAsync("user2");
            var bitcoin = await cs.GetCryptoByCryptoIdAsync("bitcoin");
            
            // ADD 4th transaction
            Transaction testTransaction4 = new Transaction()
            {
                Id = 4, Action = "Buy", Amount = 300, CryptoId = bitcoin.Id, Date = DateTime.Now.AddDays(-3),
                PriceAtDatePerCoin = 2000, UserId = user2.Id
            };
            await ts.SaveTransactionAsync(testTransaction4);
            
            List<Transaction> transactionsFromServiceAfter = await ts.GetAllTransactionsAsync();
            
            // Tests if count of all transactions after adding is 4 as expected
            Assert.Equal(4, transactionsFromServiceAfter.Count);
        }
    }
}