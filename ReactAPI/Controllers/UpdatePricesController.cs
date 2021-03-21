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
    public class UpdatePricesController : Controller
    {
        private CoingeckoAPIConsumer _coingeckoApiConsumer = new CoingeckoAPIConsumer();
        private HttpClient _client;
        private readonly CryptoDbContext _dbcontext;
        private const string Source = "COINGECKO";
        private const int DaysHistory = 30;
        
        public UpdatePricesController(CryptoDbContext context)
        {
            _dbcontext = context;
            _client = _coingeckoApiConsumer.Initial();
        }

        // GET: api/UpdatePrices
        // Method updates all ActualPrice entites in database
        [HttpGet]
        public async Task<Boolean> LoadActualPrices()
        {
            HttpResponseMessage response = await _client.GetAsync("simple/price?ids=" +
                                                                  "bitcoin%2Cethereum%2Cbinancecoin%2Ctether%2Ccardano%2Cpolkadot%2Cripple%2Cuniswap%2Clitecoin%2Cchainlink" +
                                                                  "usd-coin%2Cbitcoin-cash%2Cstellar%2Cterra-luna%2Ctheta-token%2Cwrapped-bitcoin%2Cdogecoin%2Cvechain%2Ccrypto-com-chain%2Ccosmos" +
                                                                  "&vs_currencies=usd&include_last_updated_at=true");

            if (response.IsSuccessStatusCode)
            {
                var results = response.Content.ReadAsStringAsync().Result;
                JObject jsonObject = JObject.Parse(results);
                
                updatePrice("BTC", "bitcoin", _dbcontext, jsonObject);
                updatePrice("ETH", "ethereum", _dbcontext, jsonObject);
                updatePrice("BNB", "binancecoin", _dbcontext, jsonObject);
                updatePrice("USDT", "tether", _dbcontext, jsonObject);
                updatePrice("ADA", "cardano", _dbcontext, jsonObject);
                updatePrice("DOT", "polkadot", _dbcontext, jsonObject);
                updatePrice("XRP", "ripple", _dbcontext, jsonObject);
                updatePrice("UNI", "uniswap", _dbcontext, jsonObject);
                updatePrice("LTC", "litecoin", _dbcontext, jsonObject);
                updatePrice("LINK", "chainlink", _dbcontext, jsonObject);
                updatePrice("USDC", "usd-coin", _dbcontext, jsonObject);
                updatePrice("BCH", "bitcoin-cash", _dbcontext, jsonObject);
                updatePrice("XLM", "stellar", _dbcontext, jsonObject);
                updatePrice("LUNA", "terra-luna", _dbcontext, jsonObject);
                updatePrice("THETA", "theta-token", _dbcontext, jsonObject);
                updatePrice("WBTC", "wrapped-bitcoin", _dbcontext, jsonObject);
                updatePrice("DOGE", "dogecoin", _dbcontext, jsonObject);
                updatePrice("VET", "vechain", _dbcontext, jsonObject);
                updatePrice("CRO", "crypto-com-chain", _dbcontext, jsonObject);
                updatePrice("ATOM", "cosmos", _dbcontext, jsonObject);
                return true;
            }
            return false;
        }
        
        // GET: api/UpdatePrices/history
        // Method updates all HistoryPrice entites in database
        [HttpGet("history")]
        public async Task<Boolean> LoadAllPricesHistory()
        {
            await updatePriceHistory("BTC", "bitcoin", _dbcontext);
            await updatePriceHistory("ETH", "ethereum", _dbcontext);
            await updatePriceHistory("BNB", "binancecoin", _dbcontext);
            await updatePriceHistory("USDT", "tether", _dbcontext);
            await updatePriceHistory("ADA", "cardano", _dbcontext);
            await updatePriceHistory("DOT", "polkadot", _dbcontext);
            await updatePriceHistory("XRP", "ripple", _dbcontext);
            await updatePriceHistory("UNI", "uniswap", _dbcontext);
            await updatePriceHistory("LTC", "litecoin", _dbcontext);
            await updatePriceHistory("LINK", "chainlink", _dbcontext);
            await updatePriceHistory("USDC", "usd-coin", _dbcontext);
            await updatePriceHistory("BCH", "bitcoin-cash", _dbcontext);
            await updatePriceHistory("XLM", "stellar", _dbcontext);
            await updatePriceHistory("LUNA", "terra-luna", _dbcontext);
            await updatePriceHistory("THETA", "theta-token", _dbcontext);
            await updatePriceHistory("WBTC", "wrapped-bitcoin", _dbcontext);
            await updatePriceHistory("DOGE", "dogecoin", _dbcontext);
            await updatePriceHistory("VET", "vechain", _dbcontext);
            await updatePriceHistory("CRO", "crypto-com-chain", _dbcontext);
            await updatePriceHistory("ATOM", "cosmos", _dbcontext);

            return true;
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
        
        public async Task updatePriceHistory(string CurrencyType, string CurrencyName, CryptoDbContext _dbcontext)
        {
            HttpResponseMessage response = await _client.GetAsync("coins/" + CurrencyName + "/market_chart?vs_currency=usd&days=30&interval=hourly");
            Console.WriteLine(response.IsSuccessStatusCode);
            Console.WriteLine(response.StatusCode);
            if (response.IsSuccessStatusCode)
            {
                var results = response.Content.ReadAsStringAsync().Result;
                JObject jsonObject = JObject.Parse(results);
                JArray jsonArray = (JArray)jsonObject["prices"];
                
                if (jsonArray.Count > 0)
                {
                    // get DateTime of newest HistoryPrice record
                    DateTime timeLast;
                    try
                    {
                        timeLast = _dbcontext.HistoryPrices.Where(c => c.CurrencyType == CurrencyType).Max(c => c.CaptureDate);
                    }
                    catch (Exception e)
                    {
                        timeLast = DateTime.Now.AddMonths(-DaysHistory);
                    }

                    // delete all HistoryPrice older than 30 days
                    List<HistoryPrice> entites = _dbcontext.HistoryPrices.Where(c => c.CurrencyType == CurrencyType && c.CaptureDate < timeLast.AddDays(-DaysHistory)).ToList();
                    _dbcontext.RemoveRange(entites);

                    // for all values from given jsonArray which are newest than newest HistoryPrice i our local DB, create and save new entity to database
                   for (int i = 0; i < jsonArray.Count; i++)
                    {
                        DateTime dateTime = UnixTimeStampToDateTime(Double.Parse(jsonArray[i][0].ToString().Substring(0,10)));
                        if (dateTime > timeLast)
                        {
                            HistoryPrice historyPrice = new HistoryPrice();
                            historyPrice.Source = Source;
                            historyPrice.CurrencyType = CurrencyType;
                            historyPrice.CaptureDate = dateTime;
                            historyPrice.Price = float.Parse(jsonArray[i][1].ToString());
                            _dbcontext.Add(historyPrice);
                        }
                    }
                }
                _dbcontext.SaveChanges();
            }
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