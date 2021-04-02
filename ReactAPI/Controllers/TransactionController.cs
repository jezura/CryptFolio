
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ReactAPI.Models;
using ReactAPI.Services;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class TransactionController : ControllerBase
	{
		private readonly TransactionService transactionService;

		public TransactionController(TransactionService transactionService) {
			this.transactionService = transactionService;
		}
		
		// GET: api/Transaction
		[HttpGet]
		public async Task<ActionResult<IEnumerable<Transaction>>> GetAllTransactions()
		{
			return await transactionService.GetAllTransactionsAsync();
		}
		
		// GET: api/Transaction/{userId}
		[HttpGet]
		[Route("{userId}")]
		public async Task<ActionResult<IEnumerable<Transaction>>> GetAllTransactions(int userId)
		{
			return await transactionService.GetAllTransactionsByUserIdAsync(userId);
		}

		// POST: api/Transaction/add
		[HttpPost, Route("add")]
		public async Task<IActionResult> AddTransaction([FromBody] Transaction transaction) {
			if (!ModelState.IsValid) return BadRequest(ModelState);
			await transactionService.SaveTransactionAsync(transaction);	
			return Ok(new {msg = "Transaction successfully added."});
		}
	}
}