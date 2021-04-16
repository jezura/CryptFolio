using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReactAPI.Models.Auth;
using ReactAPI.Services;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class UserController : ControllerBase {
		
		private readonly UserService userService;

		public UserController(UserService userService) {
			this.userService = userService;
		}

		// GET: api/User/detail
		[Authorize]
		[HttpGet("detail")]
		public async Task<ActionResult<UserDetail>> GetUsernameOfLoggedUser()
		{
			var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
			return new UserDetail(user);
		}
	}
}