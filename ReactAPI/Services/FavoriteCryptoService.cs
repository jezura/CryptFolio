using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;
using ReactAPI.Models.Auth;

namespace ReactAPI.Services {
	public class FavoriteCryptoService {
		
		private readonly CryptoDbContext _dbContext;
		
		public FavoriteCryptoService(CryptoDbContext dbContext) {
			_dbContext = dbContext;
		}
		
		public async Task<List<UserFavoriteCrypto>> GetUserFavoriteCryptosByUserAsync(User user)
		{
			return await _dbContext.UserFavoriteCryptos.Where(ufc => ufc.UserId == user.Id).ToListAsync();
		}
		
		public async Task DeleteUserFavoriteCryptoAsync(UserFavoriteCrypto userFavoriteCrypto)
		{
			_dbContext.UserFavoriteCryptos.Remove(userFavoriteCrypto);
			await _dbContext.SaveChangesAsync();
		}

		public async Task SaveUserFavoriteCryptoAsync(UserFavoriteCrypto userFavoriteCrypto)
		{
			await _dbContext.UserFavoriteCryptos.AddAsync(userFavoriteCrypto);
			await _dbContext.SaveChangesAsync();
		}
	}
}