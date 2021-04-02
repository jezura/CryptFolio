using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ReactAPI.Models.Auth {
	public abstract class UserBase : EntityBase {
		[Required, MaxLength(30), MinLength(3)]
		public string Username { get; set; }
		
		[Required, MaxLength(70), EmailAddress]
		public string Email { get; set; }
		
		[Required, MaxLength(70), MinLength(3)]
		[DataType(DataType.Password)]
		public string Password { get; init; }
		
		[Column(TypeName = "nvarchar(300)"), BindNever]
		public string Salt { get; init; }

		[DataType(DataType.DateTime), BindNever]
		[Column(TypeName = "DateTime")]
		public DateTime Created { get; init; }
	}
}