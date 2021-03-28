using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ReactAPI.Models.Auth {
	public abstract class UserBase {
		[Required, MaxLength(30), MinLength(3)]
		public string Username { get; set; }
		
		[Required, MaxLength(70), EmailAddress]
		public string Email { get; set; }
		
		[Required, MaxLength(70), MinLength(3)]
		[DataType(DataType.Password)]
		public string Password { get; init; }
		[BindNever]
		public string Salt { get; init; }

		[DataType(DataType.DateTime), BindNever]
		public DateTime Created { get; init; }
	}
}