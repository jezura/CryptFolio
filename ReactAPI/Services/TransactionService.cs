using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;
using ReactAPI.Models.Auth;

namespace ReactAPI.Services {
	public class TransactionService {
		
		private readonly CryptoDbContext _dbContext;
		
		public TransactionService(CryptoDbContext dbContext) {
			_dbContext = dbContext;
		}
		
		public async Task<List<Transaction>> GetAllTransactionsAsync()
		{
			return await _dbContext.Transactions.ToListAsync();
		}
		
		public async Task<List<Transaction>> GetAllTransactionsByUserAsync(User user)
		{
			return await _dbContext.Transactions.Where(t => t.UserId == user.Id).ToListAsync();
		}
		
		public bool VerifyTransactionDate(DateTime transactionDate) {
			DateTime nowDate = DateTime.Now.AddHours(1);
			return ((transactionDate > nowDate.AddDays(-30)) && (transactionDate < nowDate.AddMinutes(-50)));
		}

		public async Task SaveTransactionAsync(Transaction transaction)
		{
			await _dbContext.Transactions.AddAsync(transaction);
			await _dbContext.SaveChangesAsync();
		}
	}
}