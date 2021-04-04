using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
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
		
		public async Task<List<User>> GetAllUsersAsync()
		{
			return await _dbContext.Users.ToListAsync();
		}

		public async Task<bool> VerifyEmailAsync(string email) {
			return await _dbContext.Users.SingleOrDefaultAsync(u => u.Email == email) == null;
		}
		
		public async Task<bool> VerifyUsernameAsync(string username) {
			return await _dbContext.Users.SingleOrDefaultAsync(u => u.Username == username) == null;
		}

		public async Task<User> GetUserByUsernameAsync(string username) {
			return await _dbContext.Users.FirstOrDefaultAsync(u => u.Username.Equals(username));
		}

		public async Task UpdateRefreshTokenAsync(User user, string newRefreshToken) {
			user.RefreshTokenExpiryTime = DateTime.Now.AddMinutes(RefreshTokenExpiryTime);
			user.RefreshToken = newRefreshToken;
			await _dbContext.SaveChangesAsync();
		}

		public async Task RegisterUserAsync(UserRegistration userReg)
		{
			var generatedSalt = AuthUtils.GenerateNumber128Bit();
			var user = new User {
				Created = DateTime.Now,
				Email = userReg.Email,
				Username = userReg.Username,
				Salt = generatedSalt,
				Password = AuthUtils.HashString(userReg.Password, generatedSalt)
			};
			await _dbContext.Users.AddAsync(user);
			await _dbContext.SaveChangesAsync();
		}

		public static bool VerifyPassword(User user, string loginPassword) {
			return user.Password.Equals(AuthUtils.HashString(loginPassword, user.Salt));
		}
		
	}
}