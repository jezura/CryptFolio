using System;
using Newtonsoft.Json.Linq;

namespace ReactAPI.Models
{
    public class GraphDateTime
    {
        public string CryptoId { get; set; }
        public float[] Prices { get; set; }
        public DateTime[] DateTimes { get; set; }
    }
}