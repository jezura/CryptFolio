using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReactAPI.models
{
    public class ActualPriceLight
    {

        public string CurrencyType { get; set; }
        
        public DateTime LastUpdated { get; set; }
        
        public float Price { get; set; }
    }
}