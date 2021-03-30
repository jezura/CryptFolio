using System;
using System.Linq;
using ReactAPI.Helper;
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
			return _dbContext.Users.SingleOrDefault(u => u.Email == email) == null;
		}
		
		public bool VerifyUsername(string username) {
			return _dbContext.Users.SingleOrDefault(u => u.Username == username) == null;
		}

		public User GetUserByUsername(string username) {
			return _dbContext.Users.FirstOrDefault(u => u.Username.Equals(username));
		}

		public void UpdateRefreshToken(User user, string newRefreshToken) {
			user.RefreshTokenExpiryTime = DateTime.Now.AddMinutes(RefreshTokenExpiryTime);
			user.RefreshToken = newRefreshToken;
			_dbContext.SaveChanges();
		}

		public void RegisterUser(UserRegistration userReg)
		{
			var generatedSalt = AuthUtils.GenerateNumber128Bit();
			var user = new User {
				Created = DateTime.Now,
				Email = userReg.Email,
				Username = userReg.Username,
				Salt = generatedSalt,
				Password = AuthUtils.HashString(userReg.Password, generatedSalt)
			};
			_dbContext.Users.Add(user);
			_dbContext.SaveChanges();
		}

		public static bool VerifyPassword(User user, string loginPassword) {
			return user.Password.Equals(AuthUtils.HashString(loginPassword, user.Salt));
		}
		
	}
}