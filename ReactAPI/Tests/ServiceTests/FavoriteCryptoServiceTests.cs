using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ReactAPI.Models;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests
{
    public class FavoriteCryptoServiceTests
    {
        [Fact]
        public async Task TestGetUserFavoriteCryptosByUserAsyncMethod()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            FavoriteCryptoService fcs = new FavoriteCryptoService(test_context);
            UserService us = new UserService(test_context);

            var user1 = await us.GetUserByUsernameAsync("user1");

            List<UserFavoriteCrypto> ufcFromService = await fcs.GetUserFavoriteCryptosByUserAsync(user1);

            // Tests if all favorite cryptos for user1 from service equals to expected count of 2
            Assert.Equal(2, ufcFromService.Count);

            // Tests that returned user favorite cryptos are bitcoin and ethereum as expected
            Assert.NotNull(ufcFromService.Find(ufc => ufc.Crypto.Id.Equals("bitcoin")));
            Assert.NotNull(ufcFromService.Find(ufc => ufc.Crypto.Id.Equals("ethereum")));
            
            // Tests that returned user favorite crypto is not ripple as expected
            Assert.Null(ufcFromService.Find(ufc => ufc.Crypto.Id.Equals("ripple")));
        }

        [Fact]
        public async Task TestSaveAndDeleteUserFavoriteCryptoAsyncMethods()
        {
            CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
            await TestDataLoader.LoadTestData(test_context);
            
            FavoriteCryptoService fcs = new FavoriteCryptoService(test_context);
            UserService us = new UserService(test_context);
            CryptoService cs = new CryptoService(test_context);
            
            var user1 = await us.GetUserByUsernameAsync("user1");

            List<UserFavoriteCrypto> ufcFromServiceBefore = await fcs.GetUserFavoriteCryptosByUserAsync(user1);
            
            // Tests if count of all user favorite cryptos before adding is 2 as expected
            Assert.Equal(2, ufcFromServiceBefore.Count);

            var cryptoRipple = await cs.GetCryptoByCryptoIdAsync("ripple");
            
            // ADD 3rd favorite crypto (ripple) for user1
            UserFavoriteCrypto newUfc = new UserFavoriteCrypto()
            {
                User = user1, Crypto = cryptoRipple
            };
            await fcs.SaveUserFavoriteCryptoAsync(newUfc);
            
            List<UserFavoriteCrypto> ufcFromServiceAfter = await fcs.GetUserFavoriteCryptosByUserAsync(user1);
            
            // Tests if count of all user1 favorite cryptos after adding is 3 as expected
            Assert.Equal(3, ufcFromServiceAfter.Count);

            // DELETE ripple from user1 favorite cryptos
            await fcs.DeleteUserFavoriteCryptoAsync(newUfc);
            
            List<UserFavoriteCrypto> ufcFromServiceAfterDelete = await fcs.GetUserFavoriteCryptosByUserAsync(user1);
            
            // Tests if count of all user1 favorite cryptos after deleting is again 22 as expected
            Assert.Equal(2, ufcFromServiceAfterDelete.Count);
        }
    }
}