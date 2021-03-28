using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace ReactAPI.Helper {
	public static class AuthUtils {
		public static string GenerateNumber128Bit() {
			byte[] bytes = new byte[128 / 8];
			using (var rng = RandomNumberGenerator.Create()) {
				rng.GetBytes(bytes);
			}
			return Convert.ToBase64String(bytes);
		}

		public static string HashString(string password, string salt = null) {
			return Convert.ToBase64String(KeyDerivation.Pbkdf2(
				password: password,
				salt: Encoding.ASCII.GetBytes(salt ?? "defaultSalt"), //TODO ideally find better way for prd-env 
				prf: KeyDerivationPrf.HMACSHA1,
				iterationCount: 10000,
				numBytesRequested: 256 / 8));
		}
	}
}