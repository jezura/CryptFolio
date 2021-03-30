using System;
using Newtonsoft.Json.Linq;

namespace ReactAPI.Models
{
    public class GraphUnix
    {
        public string CryptoId { get; set; }
        public double[][] Prices { get; set; }
    }
}