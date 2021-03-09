using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReactAPI.models
{
    public class ActualPrice
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "nvarchar(30)")]
        public string CurrencyType { get; set; }

        [Column(TypeName = "nvarchar(30)")]
        public string Source { get; set; }

        public float PriceSell { get; set; }

        public float PriceBuy { get; set; }
    }
}