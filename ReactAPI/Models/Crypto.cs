using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReactAPI.Models
{
    public class Crypto
    {
        [Key]
        [Column("id")]
        public string Id { get; set; }

        [Column("market_cap_rank")]
        public int MarketCapRank { get; set; }

        [Column("image", TypeName = "nvarchar(200)")]
        public string Image { get; set; }
        
        [Column("name", TypeName = "nvarchar(30)")]
        public string Name { get; set; }
        
        [Column("symbol", TypeName = "nvarchar(10)")]
        public string Symbol { get; set; }
        
        [Column("price_change_24h")]
        public float PriceChange24H { get; set; }
        
        [Column("price_change_percentage_24h")]
        public float PriceChangePercentage24H { get; set; }
        
        [Column("ath")]
        public float Ath { get; set; }
        
        [Column("current_price")]
        public float CurrentPrice { get; set; }
        
        [DataType(DataType.DateTime)]
        [Column("last_updated", TypeName = "DateTime")]
        public DateTime LastUpdated { get; set; }
        
        [JsonIgnore]
        public ICollection<UserFavoriteCrypto> UserFavoriteCryptos { get; set; }
    }
}