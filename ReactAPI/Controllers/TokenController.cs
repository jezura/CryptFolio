using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReactAPI.Models;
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
		public IActionResult Refresh(Tokens tokenApiModel)
		{
			if (tokenApiModel is null)
				return BadRequest("Invalid client request");
			
			var principal = tokenService.GetPrincipalFromExpiredToken(tokenApiModel.AccessToken);
			var username = principal.Identity.Name; //this is mapped to the Name claim by default
			var user = userService.GetUserByUsername(username);
			
			if (user?.RefreshToken == null || user.RefreshToken != tokenApiModel.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
				return BadRequest("Invalid client request");
			
			var tokens = tokenService.GenerateTokens(principal.Claims);
			userService.UpdateRefreshToken(user, tokens.RefreshToken);
			
			return new ObjectResult(new {tokens});
		}
		
		[HttpPost, Authorize]
		[Route("revoke")]
		public IActionResult Revoke()
		{
			if (User.Identity == null) return NoContent();
			var username = User.Identity.Name;
			var user = userService.GetUserByUsername(username);
			if (user == null) return BadRequest();
			userService.UpdateRefreshToken(user, null);

			return NoContent();
		}
	}
}