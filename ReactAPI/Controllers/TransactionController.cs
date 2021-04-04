
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReactAPI.Models;
using ReactAPI.Models.Auth;
using ReactAPI.Services;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class TransactionController : ControllerBase
	{
		private readonly TransactionService transactionService;
		private readonly PortfolioService portfolioService;
		private readonly UserService userService;

		public TransactionController(TransactionService transactionService, PortfolioService portfolioService, UserService userService) {
			this.transactionService = transactionService;
			this.portfolioService = portfolioService;
			this.userService = userService;
		}
		
		// GET: api/Transaction/all
		[HttpGet]
		[Route("all")]
		public async Task<ActionResult<IEnumerable<Transaction>>> GetAllTransactions()
		{
			return await transactionService.GetAllTransactionsAsync();
		}
		
		// GET: api/Transaction/user
		[Authorize]
		[HttpGet]
		[Route("user")]
		public async Task<ActionResult<IEnumerable<Transaction>>> GetAllTransactionsForUser()
		{
			var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
			return await transactionService.GetAllTransactionsByUserAsync(user);
		}

		// POST: api/Transaction/add
		[Authorize]
		[HttpPost] 
		[Route("add")]
		public async Task<IActionResult> AddTransaction([FromBody] Transaction transaction) {
			if(! transactionService.VerifyTransactionDate(transaction.Date)) ModelState.AddModelError("Date", "Transaction date can be maximum 30 days old!");
			if (!ModelState.IsValid) 
				return BadRequest(ModelState);
			
			var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
			transaction.User = user;
			
			await transactionService.SaveTransactionAsync(transaction);
			await portfolioService.UpdatePortfolioStatusesHistory(transaction);
			return Ok(new {msg = "Transaction successfully added."});
		}
	}
}