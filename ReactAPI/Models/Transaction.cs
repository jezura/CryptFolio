using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ReactAPI.Models.Auth;

namespace ReactAPI.Models
{
    public class Transaction
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        /*[Required, Column("user_id")]
        public virtual User User { get; set; }*/
        
        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId"), Column("user_id")]
        public User User { get; set; }

        [Required]
        public string CryptoId { get; set; }
        
        [ForeignKey("CryptoId"), Column("crypto_id")]
        public Crypto Crypto { get; set; }

        /*[Required, Column("crypto_id")]
        public virtual Crypto Crypto { get; set; }*/
        
        [Required, Column("action", TypeName = "nvarchar(10)")]
        public string Action { get; set; }
        
        [Required, Column("amount")]
        public float Amount { get; set; }
        
        [Column("price_per_coin")]
        public float PriceAtDatePerCoin { get; set; }
        
        [DataType(DataType.DateTime)]
        [Column("date", TypeName = "DateTime")]
        public DateTime Date { get; set; }

    }
}