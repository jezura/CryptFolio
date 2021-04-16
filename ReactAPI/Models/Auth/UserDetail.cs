using System;

namespace ReactAPI.Models.Auth {
	public class UserDetail {
		public string Username { get; set; }
		public string Email { get; set; }
		public DateTime Created { get; set; }
		
		public UserDetail(User user)
		{
			this.Username = user.Username;
			this.Email = user.Email;
			this.Created = user.Created;
		}
	}
}