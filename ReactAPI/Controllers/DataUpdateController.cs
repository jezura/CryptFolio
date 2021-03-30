using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using ReactAPI.Helper;
using ReactAPI.Models;
using ReactAPI.Utils;

namespace ReactAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataUpdateController : Controller
    {
        private CoingeckoAPIConsumer _coingeckoApiConsumer = new CoingeckoAPIConsumer();
        private HttpClient _client;
        private readonly CryptoDbContext _dbcontext;
        private const int DaysHistory = 30;
        private static readonly string[] supportedCryptos = SupportedCryptos.GetSupportedCryptos();
        
        public DataUpdateController(CryptoDbContext context)
        {
            _dbcontext = context;
            _client = _coingeckoApiConsumer.Initial();
        }

        // GET: api/DataUpdate/Cryptos
        // Method updates all Crypto entity in database
        [HttpGet("Cryptos")]
        public async Task<Boolean> LoadActualPrices()
        {
            HttpResponseMessage response = await _client.GetAsync("coins/markets?vs_currency=usd&order=market_cap_desc&" +
                                                                  "per_page=200&page=1&sparkline=false&price_change_percentage=24h");

            if (response.IsSuccessStatusCode)
            {
                var results = response.Content.ReadAsStringAsync().Result;
                JArray jsonArray = JArray.Parse(results);
                UpdateAllCryptos(_dbcontext, jsonArray);
                return true;
            }
            return false;
        }
        
        // GET: api/DataUpdate/HistoryPrices
        // Method updates all HistoryPrice entity in database
        [HttpGet("HistoryPrices")]
        public async Task<Boolean> LoadAllPricesHistory()
        {
            for (int i = 0; i < 100; i++)
            {
                // after every 25th crypto wait 45 sec
                if (((i + 1) % 25 == 0) && (i+1) < 100)
                {
                    Console.WriteLine("Čekám 45 000 ms / 45 sec...");
                    await Task.Delay(45000);
                }
                // after every crypto wait 200 ms
                Console.WriteLine("Čekám 200 ms...");
                await Task.Delay(200);
                
                // UPDATE
                await UpdatePriceHistory(supportedCryptos[i], _dbcontext); 
            }

            return true;
        }
        
        
        // Method update all supported Crypto entity (see in 'supportedCryptos' array) in local database
        // by newest received data from COINGECKO API
        public static void UpdateAllCryptos(CryptoDbContext _dbcontext, JArray jsonArray)
        {
            foreach (var crypto in jsonArray)
            {
                JObject jsonObject = (JObject) crypto;
                foreach (var supportedCrypto in SupportedCryptos.GetSupportedCryptos())
                {
                    if (jsonObject["id"].ToString().Equals(supportedCrypto))
                    {
                        Crypto updatedCrypto = _dbcontext.Cryptos.FirstOrDefault(c => c.Id == supportedCrypto);
                        
                        // ONLY FOR FIRST INITIAL UPDATE - IT UPDATES ALL ATTRIBUTES
                        // UpdateCryptosAllData(updatedCrypto, jsonObject);
                        
                        // UPDATE variable attributes
                        updatedCrypto.CurrentPrice = float.Parse(jsonObject["current_price"].ToString());
                        updatedCrypto.MarketCapRank = (int) jsonObject["market_cap_rank"];
                        updatedCrypto.PriceChange24H = float.Parse(jsonObject["price_change_24h"].ToString());
                        updatedCrypto.PriceChangePercentage24H = float.Parse(jsonObject["price_change_percentage_24h"].ToString());
                        updatedCrypto.LastUpdated = DateTime.Parse(jsonObject["last_updated"].ToString());

                        // COMMIT TO DB
                        _dbcontext.SaveChanges();
                    }
                }
            }
        }

        // IT UPDATES ALL Crypto ATTRIBUTES - ONLY FOR FIRST INITIAL UPDATE
        public static void UpdateCryptosAllData(Crypto updatedCrypto, JObject jsonObject)
        {
            updatedCrypto.Ath = float.Parse(jsonObject["ath"].ToString());
            updatedCrypto.Image = (string) jsonObject["image"];
            updatedCrypto.Name = (string) jsonObject["name"];
            updatedCrypto.Symbol = (string) jsonObject["symbol"];
        }

        public async Task UpdatePriceHistory(string CryptoId, CryptoDbContext _dbcontext)
        {
            HttpResponseMessage response = await _client.GetAsync("coins/" + CryptoId + "/market_chart?vs_currency=usd&days=30&interval=hourly");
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
                        timeLast = _dbcontext.HistoryPrices.Where(hp => hp.Crypto.Id == CryptoId).Max(hp => hp.CaptureDate);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.StackTrace);
                        timeLast = DateTime.Now.AddMonths(-DaysHistory);
                    }

                    // delete all HistoryPrice older than 30 days
                    List<HistoryPrice> entites = _dbcontext.HistoryPrices.Where(hp => hp.Crypto.Id == CryptoId && hp.CaptureDate < timeLast.AddDays(-DaysHistory)).ToList();
                    _dbcontext.RemoveRange(entites);

                    // for all values from given jsonArray which are newest than newest HistoryPrice i our local DB, create and save new entity to database
                   for (int i = 0; i < jsonArray.Count; i++)
                    {
                        DateTime dateTime = UnixTimestampConverter.UnixTimeStampToDateTime(Double.Parse(jsonArray[i][0].ToString().Substring(0,10)));
                        if (dateTime > timeLast)
                        {
                            HistoryPrice historyPrice = new HistoryPrice();
                            historyPrice.Crypto = _dbcontext.Cryptos.FirstOrDefault(c => c.Id == CryptoId);
                            historyPrice.CaptureDate = dateTime;
                            historyPrice.Price = float.Parse(jsonArray[i][1].ToString());
                            _dbcontext.Add(historyPrice);
                        }
                    }
                }
                // COMMIT O DB
                _dbcontext.SaveChanges();
            }
        }
    }
}