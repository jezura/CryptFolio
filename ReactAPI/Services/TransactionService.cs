using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;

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
		
		public async Task<List<Transaction>> GetAllTransactionsByUserIdAsync(int userId)
		{
			return await _dbContext.Transactions.Where(t => t.UserId == userId).ToListAsync();
		}

		public async Task SaveTransactionAsync(Transaction transaction)
		{
			await _dbContext.Transactions.AddAsync(transaction);
			await _dbContext.SaveChangesAsync();
		}
	}
}