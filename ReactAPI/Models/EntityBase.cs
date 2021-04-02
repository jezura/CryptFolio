using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReactAPI.Models {
	public abstract class EntityBase : IEntityBase {
		[Key]
		[Column("id")]
		public int Id { get; set; }
	}
}