using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;

namespace ReactAPI.Services {
	public class HistoryPriceService {
		
		private readonly CryptoDbContext _dbContext;
		
		public HistoryPriceService(CryptoDbContext dbContext) {
			_dbContext = dbContext;
		}
		
		public async Task<List<HistoryPrice>> GetAllHistoryPricesForCryptoIdOrderByCaptureDateAsync(string cryptoId)
		{
			return await _dbContext.HistoryPrices.Where(hp => hp.Crypto.Id == cryptoId)
				.OrderBy(d => d.CaptureDate)
				.ToListAsync();
		}
		
		public async Task<List<HistoryPrice>> GetAllHistoryPricesForCryptoIdOlderThanXDaysAsync(string cryptoId, DateTime last, int days)
		{
			return await _dbContext.HistoryPrices.Where(hp => hp.Crypto.Id == cryptoId && hp.CaptureDate < last.AddDays(-days)).ToListAsync();
		}
		
		public DateTime GetDateTimeOfNewestHistoryPrice(string cryptoId)
		{
			return _dbContext.HistoryPrices.Where(hp => hp.Crypto.Id == cryptoId).Max(hp => hp.CaptureDate);
		}
		
		public void RemoveRange(List<HistoryPrice> historyPrices)
		{
			_dbContext.RemoveRange(historyPrices);
		}
		
		public async Task AddAsync(HistoryPrice historyPrice)
		{
			await _dbContext.AddAsync(historyPrice);
		}
		
		public async Task SaveChangesAsync()
		{
			await _dbContext.SaveChangesAsync();
		}
	}
}