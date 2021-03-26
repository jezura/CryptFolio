using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReactAPI.Models
{
    public class ActualPrice : IEntityBase
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "nvarchar(30)")]
        public string CurrencyType { get; set; }

        [Column(TypeName = "nvarchar(30)")]
        public string Source { get; set; }
        
        [DataType(DataType.DateTime)]
        [Column(TypeName = "DateTime")]
        public DateTime LastUpdated { get; set; }
        public float Price { get; set; }
    }
}