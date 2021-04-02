using System.ComponentModel.DataAnnotations;

namespace ReactAPI.Models {
	public interface IEntityBase {
		public int Id { get; set; }
	}
}