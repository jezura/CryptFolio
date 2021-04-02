using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using ReactAPI.Models.Auth;

namespace ReactAPI.Models
{
    public class Portfolio : EntityBase
    {
        [Required]
        public int UserId { get; set; }

        [JsonIgnore]
        [ForeignKey("UserId"), Column("user_id")]
        public User User { get; set; }
        
        [Column("total_value")]
        public float TotalValue { get; set; }
        
        [DataType(DataType.DateTime)]
        [Column("calculation_date", TypeName = "DateTime")]
        public DateTime CalculationDate { get; set; }
    }
}