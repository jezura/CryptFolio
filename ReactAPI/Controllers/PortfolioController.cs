
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReactAPI.Models;
using ReactAPI.Services;
using ReactAPI.Utils;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class PortfolioController : ControllerBase
	{
		private readonly PortfolioService portfolioService;
		private readonly UserService userService;

		public PortfolioController(PortfolioService portfolioService, UserService userService) {
			this.portfolioService = portfolioService;
			this.userService = userService;
		}
		
		// GET: api/Portfolio/user
		[Authorize]
		[HttpGet]
		[Route("user")]
		public async Task<ActionResult<IEnumerable<Portfolio>>> GetAllPortfolioStatsForUser()
		{
			var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
			return await portfolioService.GetAllPortfolioStatsByUserAsync(user);
		}
		
		// GET: api/Portfolio/Graph/user
		[Authorize]
		[HttpGet]
		[Route("Graph/user")]
		public async Task<ActionResult<PortfolioGraphUnix>> GetPortfolioGraphUnixForUserId()
		{
			var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
			List<Portfolio> userPortfolioStatuses =
				await portfolioService.GetAllPortfolioStatsByUserAsync(user);
			
			PortfolioGraphUnix portfolioGraphUnix = new PortfolioGraphUnix();
			
			double[][] portfolioStatuses = new double[userPortfolioStatuses.Count][];
			
			for (int i = 0; i < userPortfolioStatuses.Count; i++)
			{
				portfolioStatuses[i] = new double[2];
				portfolioStatuses[i][0] = userPortfolioStatuses[i].TotalValue;
				portfolioStatuses[i][1] = UnixTimestampConverter.DateTimeToUnixTimeStamp(userPortfolioStatuses[i].CalculationDate);
			}

			portfolioGraphUnix.PortfolioStatuses = portfolioStatuses;
			return portfolioGraphUnix;
		}
	}
}