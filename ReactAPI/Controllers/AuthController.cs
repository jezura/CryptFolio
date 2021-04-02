using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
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
		public async Task<IActionResult> Login([FromBody]UserLogin login) {
			if(login == null)
				return BadRequest("Invalid client request");

			var user = await userService.GetUserByUsernameAsync(login.Username);
			var validPassword = UserService.VerifyPassword(user, login.Password);
			if (user == null || !validPassword) 
				return Unauthorized();

			var claims = new List<Claim> {
				new(ClaimTypes.Name, user.Username),
				new(ClaimTypes.Role, "Admin"),
			};
			
			var tokens = tokenService.GenerateTokens(claims);
			await userService.UpdateRefreshTokenAsync(user, tokens.RefreshToken);
			
			return Ok(new {accessToken = tokens.AccessToken, refreshToken = tokens.RefreshToken});
		}

		[HttpPost, Route("register")]
		public async Task<IActionResult> Register([FromBody] UserRegistration userReg) {
			if(! await userService.VerifyEmailAsync(userReg.Email)) ModelState.AddModelError("Email", "User with same email already exists!");
			if(! await userService.VerifyUsernameAsync(userReg.Username)) ModelState.AddModelError("Username", "User with same username already exists!");
			if (!ModelState.IsValid) return BadRequest(ModelState);
			await userService.RegisterUserAsync(userReg);	
			return Ok(new {msg = "User successfully registered."});
		}

		[AcceptVerbs("GET", "POST")]
		public async Task<IActionResult> VerifyEmail(string email) {
			return new JsonResult(! await userService.VerifyEmailAsync(email) ? $"Email {email} is already in use.": true);
		}
	}
}