using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;
using ReactAPI.Models.Auth;

namespace ReactAPI.Services {
	public class PortfolioService {
		
		private readonly CryptoDbContext _dbContext;
		
		public PortfolioService(CryptoDbContext dbContext) {
			_dbContext = dbContext;
		}
		
		public async Task<List<Portfolio>> GetAllPortfolioStatsByUserAsync(User user)
		{
			return await _dbContext.Portfolios.Where(p => p.UserId == user.Id).OrderBy(p => p.CalculationDate).ToListAsync();
		}
		
		public async Task UpdatePortfolioStatusesHistory(Transaction transaction)
		{
			// get list of all portfolio statuses history after newly added transaction (portfolio statuses to recalculate)
			List<Portfolio> portfolioStatusesAfterTransaction = 
				await _dbContext.Portfolios.
				Where(p => p.UserId == transaction.UserId
				&& p.CalculationDate >= transaction.Date).ToListAsync();

			// for each portfolio status which needs to be updated
			foreach (var portfolioStatus in portfolioStatusesAfterTransaction)
			{
				// get datetime of portfolio status calculation
				DateTime portfolioStatusCalcDate = portfolioStatus.CalculationDate;

				// find timely nearest history price record in database
				HistoryPrice nearestPrice = await _dbContext.HistoryPrices
					.Where(hp => hp.Crypto.Id == transaction.CryptoId)
					.OrderBy(hp => hp.CaptureDate > portfolioStatusCalcDate
						? hp.CaptureDate - portfolioStatusCalcDate
						: portfolioStatusCalcDate - hp.CaptureDate)
					.Take(1).FirstAsync();
				
				Console.WriteLine("Price for status date: " + portfolioStatusCalcDate + " is: " + nearestPrice.Price + " from date: " + nearestPrice.CaptureDate);
				
				// update current portfolio history status total value (by nearest price and crypto amount)
				if (transaction.Action.Equals("Buy"))
				{
					// BUY action
					portfolioStatus.TotalValue += (transaction.Amount * nearestPrice.Price);
				}
				else
				{
					//SOLD action
					portfolioStatus.TotalValue -= (transaction.Amount * nearestPrice.Price);
				}
			}
			// COMMIT TO DB
			await _dbContext.SaveChangesAsync();
		}
		
		public async Task RemoveTransactionInfluenceInPortfolioStatusesHistory(Transaction transaction)
		{
			// get list of all portfolio statuses history influenced by deleted transaction (portfolio statuses to correct)
			List<Portfolio> portfolioStatusesAfterTransaction = 
				await _dbContext.Portfolios.
					Where(p => p.UserId == transaction.UserId
					           && p.CalculationDate >= transaction.Date 
					           && p.CalculationDate <= DateTime.Now.AddHours(2)).ToListAsync();

			// for each portfolio status which needs to be corrected
			foreach (var portfolioStatus in portfolioStatusesAfterTransaction)
			{
				// get datetime of portfolio status calculation
				DateTime portfolioStatusCalcDate = portfolioStatus.CalculationDate;

				// find timely nearest history price record in database
				HistoryPrice nearestPrice = await _dbContext.HistoryPrices
					.Where(hp => hp.Crypto.Id == transaction.CryptoId)
					.OrderBy(hp => hp.CaptureDate > portfolioStatusCalcDate
						? hp.CaptureDate - portfolioStatusCalcDate
						: portfolioStatusCalcDate - hp.CaptureDate)
					.Take(1).FirstAsync();
				
				Console.WriteLine("Price for status date: " + portfolioStatusCalcDate + " is: " + nearestPrice.Price + " from date: " + nearestPrice.CaptureDate);
				
				// update current portfolio history status total value (by nearest price and crypto amount)
				if (transaction.Action.Equals("Buy"))
				{
					// BUY action
					portfolioStatus.TotalValue -= (transaction.Amount * nearestPrice.Price);
				}
				else
				{
					//SOLD action
					portfolioStatus.TotalValue += (transaction.Amount * nearestPrice.Price);
				}
			}
			// COMMIT TO DB
			await _dbContext.SaveChangesAsync();
		}
		
		public async Task CreateNewUserPortfolio30DaysHistory(User user)
		{
			DateTime now = DateTime.Now;
			DateTime nowHours = new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0);
			int hours = 30 * 24;


			for (int i = 0; i <= hours; i += 4)
			{
				Portfolio p = new Portfolio();
				p.User = user;
				p.CalculationDate = nowHours.AddHours(-i);
				p.TotalValue = 0;
				await SavePortfolioStatusAsync(p);
			}
		}
		
		public async Task<bool> HasUserPortfolioHistory(User user)
		{
			var count = await _dbContext.Portfolios
				.CountAsync(p => p.UserId == user.Id);
			return count > 0;
		}
		
		public async Task SavePortfolioStatusAsync(Portfolio portfolio)
		{
			await _dbContext.Portfolios.AddAsync(portfolio);
			await _dbContext.SaveChangesAsync();
		}
	}
}