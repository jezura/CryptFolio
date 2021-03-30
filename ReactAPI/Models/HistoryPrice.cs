using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReactAPI.Models
{
    public class HistoryPrice
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Required, Column("crypto_id")]
        public virtual Crypto Crypto { get; set; }
        
        [DataType(DataType.DateTime)]
        [Column("capture_date", TypeName = "DateTime")]
        public DateTime CaptureDate { get; set; }
        
        [Column("price")]
        public float Price { get; set; }
    }
}