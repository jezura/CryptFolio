using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReactAPI.Models.Auth {
	public class User : UserBase, IEntityBase {
		[Key]
		public int Id { get; set; }
		
		public string RefreshToken { get; set; }
		
		[DataType(DataType.DateTime)]
		[Column(TypeName = "DateTime")]
		public DateTime? RefreshTokenExpiryTime { get; set; }
	}
}