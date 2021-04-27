using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using ReactAPI.Models;
using ReactAPI.Models.Auth;
using ReactAPI.Services;
using Xunit;
using static ReactAPI.Services.UserService;

namespace ReactAPI.Tests {
	public class UserServiceTests {
		private const string Password = "Test123";
		private const string Username = "123User.-$@#";
		private const string Email = "user@test.cz";

		private static readonly Dictionary<string, string> Dict = new() {
			{"secretKey", "bestSecretKeyEver"}
		};

		private static readonly IConfiguration Config = new ConfigurationBuilder()
			.AddInMemoryCollection(Dict)
			.Build();
		

		[Fact]
		public async Task SaveAndLoadUserTest() {
			CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
			
			UserService userService = new UserService(test_context);
			await RegisterTestUser(userService);

			var allUsers = await userService.GetAllUsersAsync();
			var user = await userService.GetUserByUsernameAsync(Username);
			
			Assert.Single(allUsers);
			Assert.Equal(allUsers[0].Username, Username);
			Assert.NotEqual(allUsers[0].Password, Password);
			
			Assert.Equal(user.Username, Username);
			Assert.Equal(user.Password, allUsers[0].Password);
		}

		[Fact]
		public async Task UserVerificationTest() {
			CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
			await TestDataLoader.LoadTestData(test_context);
			
			UserService userService = new UserService(test_context);
			await RegisterTestUser(userService);
			var user = await userService.GetUserByUsernameAsync(Username);
			var isValid = VerifyPassword(user, Password);

			Assert.True(isValid);
			Assert.True(!await userService.VerifyEmailAsync(Email));
			Assert.True(!await userService.VerifyUsernameAsync(Username));
		}
		
		[Fact]
		public async Task UpdateRefreshTokenTest() {
			CryptoDbContext test_context = InMemoryTestDatabase.GetInMemoryTestDbContext();
			await TestDataLoader.LoadTestData(test_context);
			
			UserService userService = new UserService(test_context);
			TokenService tokenService = new TokenService(Config);
			await RegisterTestUser(userService);

			var userBefore = await userService.GetUserByUsernameAsync(Username);
			var refreshTokenBefore = userBefore.RefreshToken;

			var claims = TokenService.CreateClaims(userBefore.Username);
			var tokens = tokenService.GenerateTokens(claims);
			await userService.UpdateRefreshTokenAsync(userBefore, tokens.RefreshToken);
			var userAfter = await userService.GetUserByUsernameAsync(Username);

			Assert.NotEqual(refreshTokenBefore, userAfter.RefreshToken);
			Assert.NotEmpty(userAfter.RefreshToken);
			var expiryTime = userAfter.RefreshTokenExpiryTime;
			Assert.True(expiryTime.HasValue);
			Assert.True(expiryTime.Value > DateTime.Now.AddMinutes(RefreshTokenExpiryTime-1) && 
						expiryTime.Value < DateTime.Now.AddMinutes(RefreshTokenExpiryTime+1));
		}
		
		private static async Task RegisterTestUser(UserService userService) {
			UserRegistration userReg1 = new UserRegistration {Username = Username, Email = Email, Password = Password};
			await userService.RegisterUserAsync(userReg1);
		}
	}
}