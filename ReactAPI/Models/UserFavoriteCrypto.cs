using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using ReactAPI.Models.Auth;

namespace ReactAPI.Models
{
    public class UserFavoriteCrypto
    {
        [JsonIgnore]
        public int UserId { get; set; }

        [JsonIgnore]
        [ForeignKey("UserId"), Column("user_id")]
        public User User { get; set; }

        [Required]
        public string CryptoId { get; set; }
        
        [JsonIgnore]
        [ForeignKey("CryptoId"), Column("crypto_id")]
        public Crypto Crypto { get; set; }
    }
}