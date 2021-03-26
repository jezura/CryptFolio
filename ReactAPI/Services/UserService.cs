using System;
using System.Linq;
using ReactAPI.Models;
using ReactAPI.Models.Auth;

namespace ReactAPI.Services {
	public class UserService {
		private const int RefreshTokenExpiryTime = 30;
		
		private readonly CryptoDbContext _dbContext;
		
		public UserService(CryptoDbContext dbContext) {
			_dbContext = dbContext;
		}

		public bool VerifyEmail(string email) {
			return _dbContext.Users.SingleOrDefault(u => u.Email == email) != null;
		}

		public User GetUserByUsername(string username) {
			return _dbContext.Users.FirstOrDefault(u => u.Username.Equals(username));
		}

		public void UpdateRefreshToken(User user, string newRefreshToken) {
			user.RefreshTokenExpiryTime = DateTime.Now.AddMinutes(RefreshTokenExpiryTime);
			user.RefreshToken = newRefreshToken;
			_dbContext.SaveChanges();
		}
	}
}