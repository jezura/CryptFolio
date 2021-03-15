using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ReactAPI.Helper;
using ReactAPI.models;

namespace ReactAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoadPricesController : Controller
    {
        private CoingeckoAPIConsumer _coingeckoApiConsumer = new CoingeckoAPIConsumer();
        private readonly CryptoDbContext _dbcontext;
        
        public LoadPricesController(CryptoDbContext context)
        {
            _dbcontext = context;
        }

        // GET: api/UpdatePrices
        // Method updates all ActualPrice entites in database
        [HttpGet]
        public async Task<Boolean> LoadActualPrices()
        {
            HttpClient client = _coingeckoApiConsumer.Initial();
            HttpResponseMessage response = await client.GetAsync("simple/price?ids=bitcoin%2Cethereum%2Cripple%2Clitecoin%2Cada%2Cdash%2Cbitcoin-cash&vs_currencies=usd&include_last_updated_at=true");

            if (response.IsSuccessStatusCode)
            {
                var results = response.Content.ReadAsStringAsync().Result;
                JObject jsonObject = JObject.Parse(results);
                
                updatePrice("BTC", "bitcoin", _dbcontext, jsonObject);
                updatePrice("ETH", "ethereum", _dbcontext, jsonObject);
                updatePrice("XRP", "ripple", _dbcontext, jsonObject);
                updatePrice("DASH", "dash", _dbcontext, jsonObject);
                updatePrice("LTC", "litecoin", _dbcontext, jsonObject);
                updatePrice("BCH", "bitcoin-cash", _dbcontext, jsonObject);
                return true;
            }
            return false;
        }
        
        // Method update selected [attr: CurrencyType, attr: CurrencyName] ActualPrice entity in database
        // by newest received data from COINGECKO API
        public static void updatePrice(string CurrencyType, string CurrencyName, CryptoDbContext _dbcontext, JObject jsonObject)
        {
            var btcActualPrice = _dbcontext.ActualPrices.FirstOrDefault(c => c.CurrencyType == CurrencyType);
            btcActualPrice.Price = float.Parse(jsonObject[CurrencyName]["usd"].ToString());
            btcActualPrice.LastUpdated =
                UnixTimeStampToDateTime(double.Parse(jsonObject[CurrencyName]["last_updated_at"].ToString()));
            _dbcontext.SaveChanges();
        }

        // Method converts UNIX timestamp double value to valid DateTime format
        public static DateTime UnixTimeStampToDateTime( double unixTimeStamp )
        {
            // Unix timestamp is seconds past epoch
            System.DateTime dtDateTime = new DateTime(1970,1,1,0,0,0,0,System.DateTimeKind.Utc);
            dtDateTime = dtDateTime.AddSeconds( unixTimeStamp ).ToLocalTime();
            return dtDateTime;
        }
    }
}