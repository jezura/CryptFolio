using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReactAPI.Models.Auth;
using ReactAPI.Services;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class TokenController : ControllerBase {
		
		private readonly ITokenService tokenService;
		private readonly UserService userService;

		public TokenController(UserService userService, ITokenService tokenService) {
			this.userService = userService;
			this.tokenService = tokenService;
		}

		[HttpPost]
		[Route("refresh")]
		public async Task<IActionResult> Refresh([FromBody]Tokens tokens)
		{
			if (tokens is null)
				return BadRequest("Invalid client request");
			
			var principal = tokenService.GetPrincipalFromExpiredToken(tokens.AccessToken);
			if (principal.Identity == null)
				return BadRequest("Invalid token identity");
			var username = principal.Identity.Name; //this is mapped to the Name claim by default
			var user = await userService.GetUserByUsernameAsync(username);
		
			if (user?.RefreshToken == null || user.RefreshToken != tokens.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
				return BadRequest("Invalid client request");
		
			var newTokens = tokenService.GenerateTokens(principal.Claims);
			await userService.UpdateRefreshTokenAsync(user, newTokens.RefreshToken);
		
			return new ObjectResult(new {accessToken = newTokens.AccessToken, refreshToken = newTokens.RefreshToken});
			
		}
		
		[Authorize]
		[HttpPost]
		[Route("revoke")]
		public async Task<IActionResult> Revoke() {
			if (User.Identity == null) return Problem(statusCode: 500, instance: User.ToString(), detail: "User.Identity is null");
			var username = User.Identity.Name;
			var user = await userService.GetUserByUsernameAsync(username);
			if (user == null) return BadRequest();
			await userService.UpdateRefreshTokenAsync(user, null);
			//SignOut(); No authenticationScheme was specified, and there was no DefaultSignOutScheme found.
			//The default schemes can be set using either AddAuthentication(string defaultScheme)
			//or AddAuthentication(Action<AuthenticationOptions> configureOptions).
			return Ok(new { msg = $"User: {user.Username} was successfully logged out."});
		}
	}
}