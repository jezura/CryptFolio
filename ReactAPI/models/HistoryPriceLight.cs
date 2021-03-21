using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReactAPI.models
{
    public class HistoryPriceLight
    {

        public string CurrencyType { get; set; }
        
        public DateTime CaptureDate { get; set; }
        
        public float Price { get; set; }
    }
}