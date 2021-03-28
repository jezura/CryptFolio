using System;
using System.ComponentModel.DataAnnotations;

namespace ReactAPI.Models.Auth {
	public class User : UserBase, IEntityBase {
		[Key]
		public int Id { get; set; }
		public string RefreshToken { get; set; }
		[DataType(DataType.DateTime)]
		public DateTime? RefreshTokenExpiryTime { get; set; }


	}
}