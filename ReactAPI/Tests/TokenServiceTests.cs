using System.Collections.Generic;
using Microsoft.Extensions.Configuration;
using ReactAPI.Services;
using Xunit;

namespace ReactAPI.Tests {
	public class TokenServiceTests {

		private static readonly IConfiguration Config = new ConfigurationBuilder()
			.AddInMemoryCollection(new Dictionary<string, string>{{"secretKey", "bestSecretKeyEver"}})
			.Build();

		private const string username = "TestUser";

		[Fact]
		public void GenerateTokensTest() {
			TokenService tokenService = new TokenService(Config);
			var tokens = tokenService.GenerateTokens(TokenService.CreateClaims(username));
			var principal = tokenService.GetPrincipalFromExpiredToken(tokens.AccessToken);
			Assert.NotNull(principal.Identity);
			Assert.Equal(principal.Identity.Name, username);
		}
	}
}