
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;
using ReactAPI.Services;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class TransactionController : ControllerBase
	{
		private readonly TransactionService transactionService;
		private readonly PortfolioService portfolioService;
		private readonly UserService userService;
		private readonly FavoriteCryptoService favoriteCryptoService;

		public TransactionController(TransactionService transactionService, PortfolioService portfolioService, 
			UserService userService, FavoriteCryptoService favoriteCryptoService) {
			this.transactionService = transactionService;
			this.portfolioService = portfolioService;
			this.userService = userService;
			this.favoriteCryptoService = favoriteCryptoService;
		}
		
		// GET: api/Transaction/all
		[Authorize]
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
			if(!transactionService.VerifyTransactionDate(transaction.Date)) ModelState.AddModelError("Date", "Transaction date can be present or maximum 30 days old!");
			if (!ModelState.IsValid) 
				return BadRequest(ModelState);
			
			var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
			transaction.User = user;
			
			// create new 30 days portfolio history (with 0 total amounts) for new user, if it is his 1st transaction
			if (! await portfolioService.HasUserPortfolioHistory(user))
			{
				await portfolioService.CreateNewUserPortfolio30DaysHistory(user);
			}

			// save transaction
			await transactionService.SaveTransactionAsync(transaction);
			
			// update history portfolio statuses
			await portfolioService.UpdatePortfolioStatusesHistory(transaction);
			
			// add crypto from transaction to user favorites (if is not already added)
			UserFavoriteCrypto userFavoriteCrypto = new UserFavoriteCrypto();
			userFavoriteCrypto.User = user;
			userFavoriteCrypto.CryptoId = transaction.CryptoId;
			try
			{
				await favoriteCryptoService.SaveUserFavoriteCryptoAsync(userFavoriteCrypto);
			}
			catch (DbUpdateException)
			{
				Console.WriteLine("Duplicity - not adding");
			}
			
			return Ok(new {msg = "Transaction successfully added."});
		}
		
		// GET: api/Transaction/delete/{transactionId}
		[Authorize]
		[HttpGet] 
		[Route("delete/{transactionId}")]
		public async Task<ActionResult> DeleteTransactionByTransactionId(int transactionId)
		{
			var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
			var transaction = await transactionService.GetTransactionsByUserAndTransactionIdAsync(user, transactionId);
			
			if (transaction != null)
			{
				if (!transactionService.VerifyTransactionDate(transaction.Date))
				{
					return BadRequest("Removing transaction date can be present or maximum 30 days old!");
				}
				
				await transactionService.DeleteTransactionAsync(transaction);
				await portfolioService.RemoveTransactionInfluenceInPortfolioStatusesHistory(transaction);
			}
			else
			{
				return BadRequest("Transaction was not found");
			}

			return Ok(new {msg = "Transaction successfully removed."});
		}
	}
}