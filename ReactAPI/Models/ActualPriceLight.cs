using System;

namespace ReactAPI.Models
{
    public class ActualPriceLight
    {

        public string CurrencyType { get; set; }
        
        public DateTime LastUpdated { get; set; }
        
        public float Price { get; set; }
    }
}