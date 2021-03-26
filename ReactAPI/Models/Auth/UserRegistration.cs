using System.ComponentModel.DataAnnotations;

namespace ReactAPI.Models.Auth {
	public class UserRegistration : UserBase{
		[Compare("Password", ErrorMessage = "Password and confirmation password not match.")]
		public string ConfirmPassword { get; set; }
	}
}