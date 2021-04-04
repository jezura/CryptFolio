using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReactAPI.Models.Auth {
	public class User : UserBase {
		public string RefreshToken { get; set; }
		
		[DataType(DataType.DateTime)]
		[Column(TypeName = "DateTime")]
		public DateTime? RefreshTokenExpiryTime { get; set; }
		
		[JsonIgnore]
		public ICollection<UserFavoriteCrypto> UserFavoriteCryptos { get; set; }
	}
}