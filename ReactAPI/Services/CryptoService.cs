using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;

namespace ReactAPI.Services {
	public class CryptoService {
		
		private readonly CryptoDbContext _dbContext;
		
		public CryptoService(CryptoDbContext dbContext) {
			_dbContext = dbContext;
		}
		
		public async Task<List<Crypto>> GetAllCryptosAsync()
		{
			return await _dbContext.Cryptos.ToListAsync();
		}
		
		public async Task<Crypto> GetCryptoByCryptoIdAsync(string cryptoId)
		{
			return await _dbContext.Cryptos.FirstOrDefaultAsync(c => c.Id == cryptoId);
		}

		public async Task SaveChangesAsync()
		{
			await _dbContext.SaveChangesAsync();
		}
	}
}