using System;

namespace ReactAPI.Models
{
    public class HistoryPriceLight
    {

        public string CurrencyType { get; set; }
        
        public DateTime CaptureDate { get; set; }
        
        public float Price { get; set; }
    }
}