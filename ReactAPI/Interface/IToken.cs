using System.Collections.Generic;
using System.Security.Claims;
using ReactAPI.Models;
using ReactAPI.Models.Auth;

namespace ReactAPI.Services {
	public interface ITokenService
	{
		Tokens GenerateTokens(IEnumerable<Claim> claims);
		ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
	}
}