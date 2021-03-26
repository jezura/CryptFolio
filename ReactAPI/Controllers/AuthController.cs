using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using ReactAPI.Models.Auth;
using ReactAPI.Services;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase {
		
		private readonly ITokenService tokenService;
		private readonly UserService userService;

		public AuthController(UserService userService, ITokenService tokenService) {
			this.userService = userService;
			this.tokenService = tokenService;
		}

		[HttpPost, Route("login")]
		public IActionResult Login([FromBody]UserLogin login) {
			if(login == null)
				return BadRequest("Invalid client request");

			var user = userService.GetUserByUsername(login.Username);
			if (user == null) 
				return Unauthorized();

			var claims = new List<Claim> {
				new(ClaimTypes.Name, user.Username),
				// new(ClaimTypes.Role, "Admin")
			};
			
			var tokens = tokenService.GenerateTokens(claims);
			userService.UpdateRefreshToken(user, tokens.RefreshToken);
			
			return Ok(new {tokens});
		}

		[HttpPost, Route("register")]
		public IActionResult Register([FromBody] UserRegistration userReg) {
			if (!ModelState.IsValid) return BadRequest(new { message = "Validation error" });
			
			return Ok();
		}

		[AcceptVerbs("GET", "POST")]
		public IActionResult VerifyEmail(string email) {
			return new JsonResult(!userService.VerifyEmail(email) ? $"Email {email} is already in use.": true);
		}
	}
}