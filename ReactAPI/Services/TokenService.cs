using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ReactAPI.Models.Auth;

namespace ReactAPI.Services {
	public class TokenService : ITokenService {

		private readonly IConfiguration _config;

		public TokenService(IConfiguration config) {
			_config = config;
		}

		public static List<Claim> CreateClaims(string username) {
			return new() {
				new (ClaimTypes.Name, username),
				new(ClaimTypes.Role, "User"),
			};
		}

		private string GenerateAccessToken(IEnumerable<Claim> claims) {
			var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.GetValue<string>("secretKey")));
			var signinCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);
			var tokeOptions = new JwtSecurityToken(
				issuer: "https://localhost:5001",
				audience: "https://localhost:5001",
				claims: claims,
				// it expires after 5 minutes from generating
				expires: DateTime.Now,
				signingCredentials: signinCredentials
			);
			var tokenString = new JwtSecurityTokenHandler().WriteToken(tokeOptions);
			return tokenString;
		}

		private string GenerateRefreshToken() {
			var randomNumber = new byte[32];
			using var rng = RandomNumberGenerator.Create();
			rng.GetBytes(randomNumber);
			return Convert.ToBase64String(randomNumber);
		}

		public Tokens GenerateTokens(IEnumerable<Claim> claims) {
			return new() {AccessToken = GenerateAccessToken(claims), RefreshToken = GenerateRefreshToken()};
		}

		public ClaimsPrincipal GetPrincipalFromExpiredToken(string token) {
			var tokenValidationParameters = new TokenValidationParameters {
				ValidateAudience = false, //you might want to validate the audience and issuer depending on your use case
				ValidateIssuer = false,
				ValidateIssuerSigningKey = true,
				IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.GetValue<string>("secretKey"))),
				ValidateLifetime = false //here we are saying that we don't care about the token's expiration date
			};
			var tokenHandler = new JwtSecurityTokenHandler();
			var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
			var jwtSecurityToken = securityToken as JwtSecurityToken;
			if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
				throw new SecurityTokenException("Invalid token");
			return principal;
		}
	}
}