using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using ReactAPI.Helper;
using ReactAPI.Models;
using ReactAPI.Models.Auth;
using ReactAPI.Services;
using ReactAPI.Utils;

namespace ReactAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataUpdateController : Controller
    {
        private const int DaysHistory = 30;
        private static readonly string[] supportedCryptos = SupportedCryptos.GetSupportedCryptos();
        private readonly CryptoService cryptoService;
        private readonly HistoryPriceService historyPriceService;
        private readonly UserService userService;
        private readonly TransactionService transactionService;
        private readonly PortfolioService portfolioService;
        private HttpClient _client;
        private CoingeckoAPIConsumer _coingeckoApiConsumer = new CoingeckoAPIConsumer();

        public DataUpdateController(CryptoService cryptoService, HistoryPriceService historyPriceService,
            UserService userService, TransactionService transactionService, PortfolioService portfolioService)
        {
            this.cryptoService = cryptoService;
            this.historyPriceService = historyPriceService;
            this.userService = userService;
            this.transactionService = transactionService;
            this.portfolioService = portfolioService;
            _client = _coingeckoApiConsumer.Initial();
        }

        // GET: api/DataUpdate/Cryptos
        // Method updates all Crypto entity in database
        [HttpGet("Cryptos")]
        public async Task<Boolean> UpdateAllCryptoData()
        {
            HttpResponseMessage response = await _client.GetAsync(
                "coins/markets?vs_currency=usd&order=market_cap_desc&" +
                "per_page=200&page=1&sparkline=false&price_change_percentage=24h");

            if (response.IsSuccessStatusCode)
            {
                var results = response.Content.ReadAsStringAsync().Result;
                JArray jsonArray = JArray.Parse(results);
                await UpdateAllCryptos(jsonArray, false);
                return true;
            }

            return false;
        }
        
        // GET: api/DataUpdate/CryptosAndHistoryPrices
        // Method updates all Crypto entity in database and during it adds also new price record to HistoryPrice
        // for all supported cryptos
        [HttpGet("CryptosAndHistoryPrices")]
        public async Task<Boolean> UpdateCryptoAndAddHistoryPriceRecord()
        {
            HttpResponseMessage response = await _client.GetAsync(
                "coins/markets?vs_currency=usd&order=market_cap_desc&" +
                "per_page=200&page=1&sparkline=false&price_change_percentage=24h");

            if (response.IsSuccessStatusCode)
            {
                var results = response.Content.ReadAsStringAsync().Result;
                JArray jsonArray = JArray.Parse(results);
                await UpdateAllCryptos(jsonArray, true);
                return true;
            }

            return false;
        }

        // GET: api/DataUpdate/HistoryPrices
        // Method updates all HistoryPrice entity in database
        [HttpGet("HistoryPrices")]
        public async Task<Boolean> UpdateAllHistoryPrices()
        {
            for (int i = 0; i < 100; i++)
            {
                // after every 25th crypto wait 45 sec
                if (((i + 1) % 25 == 0) && (i + 1) < 100)
                {
                    Console.WriteLine("Čekám 45 000 ms / 45 sec...");
                    await Task.Delay(45000);
                }

                // after every crypto wait 200 ms
                Console.WriteLine("Čekám 200 ms...");
                await Task.Delay(200);

                // UPDATE
                await UpdatePriceHistory(supportedCryptos[i]);
            }

            return true;
        }

        // GET: api/DataUpdate/Portfolios
        // Method calculate new portfolio status record (mainly current value and calculation date) for each user
        [HttpGet("Portfolios")]
        public async Task<Boolean> CalculateAllPortfolioStatus()
        {
            // list of all registered users
            List<User> allUsers = await userService.GetAllUsersAsync();

            // for each user >> calculate actual portfolio stat using transactions (crypto, amount) and actual crypto prices
            foreach (var user in allUsers)
            {
                // create new portfolio status
                Portfolio portfolioStatus = new Portfolio();
                float amount = 0;
                
                // get all users transactions
                List<Transaction> userTransactions = await transactionService.GetAllTransactionsByUserAsync(user);
                List<string> cryptoIds = new List<string>();
                
                // get list of all user transacted cryptoIds (list of cryptos with which the user traded)
                foreach (var userTransaction in userTransactions)
                {
                    if(!cryptoIds.Contains(userTransaction.CryptoId))
                    {
                        cryptoIds.Add(userTransaction.CryptoId);
                    }
                }

                // for each user traded crypto get crypto transactions and calculate actual price value
                foreach (var cryptoId in cryptoIds)
                {
                    double cryptoActualPrice = cryptoService.GetCryptoByCryptoIdAsync(cryptoId).Result.CurrentPrice;
                    List<Transaction> cryptoTransactions = userTransactions.FindAll(t => t.CryptoId == cryptoId);
                    foreach (var ct in cryptoTransactions)
                    {
                        if (ct.Action.Equals("Buy"))
                        {
                            // BUY action
                            amount += (ct.Amount * (float) cryptoActualPrice);
                        }
                        else
                        {
                            //SOLD action
                            amount -= (ct.Amount * (float) cryptoActualPrice);
                        }
                    }
                }
                portfolioStatus.User = user;
                portfolioStatus.CalculationDate = DateTime.Now;
                portfolioStatus.TotalValue = amount;
                
                // COMMIT TO DB
                await portfolioService.SavePortfolioStatusAsync(portfolioStatus);
            }
            return true;
        }

        // Method update all supported Crypto entity (see in 'supportedCryptos' array) in local database
        // by newest received data from COINGECKO API
        private async Task UpdateAllCryptos(JArray jsonArray, bool addRecordToHistoryPrices)
        {
            foreach (var crypto in jsonArray)
            {
                JObject jsonObject = (JObject) crypto;
                foreach (var supportedCrypto in SupportedCryptos.GetSupportedCryptos())
                {
                    if (jsonObject["id"].ToString().Equals(supportedCrypto))
                    {
                        Crypto updatedCrypto = await cryptoService.GetCryptoByCryptoIdAsync(supportedCrypto);

                        // ONLY FOR FIRST INITIAL UPDATE - IT UPDATES ALSO STATIC ATTRIBUTES
                        // UpdateCryptosAllData(updatedCrypto, jsonObject);

                        // UPDATE variable attributes
                        updatedCrypto.CurrentPrice = (double) (jsonObject["current_price"]);
                        updatedCrypto.MarketCapRank = (int) jsonObject["market_cap_rank"];
                        updatedCrypto.PriceChange24H = (double) (jsonObject["price_change_24h"]);
                        updatedCrypto.PriceChangePercentage24H = (double) (jsonObject["price_change_percentage_24h"]);
                        updatedCrypto.MarketCap = (long) jsonObject["market_cap"];
                        updatedCrypto.Ath = (double) (jsonObject["ath"]);
                        updatedCrypto.LastUpdated = DateTime.Parse(jsonObject["last_updated"].ToString()).AddHours(2);
                        
                        if (jsonObject["circulating_supply"].Type != JTokenType.Null)
                        {
                            updatedCrypto.CirculatingSupply = (double) jsonObject["circulating_supply"];
                        }
                        else
                        {
                            updatedCrypto.CirculatingSupply = 0;
                        }

                        if (jsonObject["total_supply"].Type != JTokenType.Null)
                        {
                            updatedCrypto.TotalSupply = (double) jsonObject["total_supply"];
                        }
                        else
                        {
                            updatedCrypto.TotalSupply = 0;
                        }

                        // COMMIT TO DB
                        await cryptoService.SaveChangesAsync();

                        if (addRecordToHistoryPrices)
                        {
                            await AddNewHistoryPriceRecordDuringCryptoUpdate(updatedCrypto);
                        }
                    }
                }
            }
        }

        // IT UPDATES ALSO STATIC Crypto ATTRIBUTES - ONLY FOR FIRST INITIAL CREATE
        private static void UpdateCryptosAllData(Crypto updatedCrypto, JObject jsonObject)
        {
            updatedCrypto.Image = (string) jsonObject["image"];
            updatedCrypto.Name = (string) jsonObject["name"];
            updatedCrypto.Symbol = (string) jsonObject["symbol"];
        }
        
        // delete all HistoryPrice older than 30 days
        private async Task DeleteHistoryPricesOlderThan30Days(string cryptoId, DateTime timeLast)
        {
            List<HistoryPrice> entity =
                await historyPriceService.GetAllHistoryPricesForCryptoIdOlderThanXDaysAsync(cryptoId, timeLast, 
                    DaysHistory);
            historyPriceService.RemoveRange(entity);
        }
        
        // method crete new record in HistoryPrices during Crypto data update
        private async Task AddNewHistoryPriceRecordDuringCryptoUpdate(Crypto updatedCrypto)
        {
            // ADD NEW RECORD
            HistoryPrice historyPrice = new HistoryPrice();
            historyPrice.Crypto = updatedCrypto;
            historyPrice.Price = (float) updatedCrypto.CurrentPrice;
            historyPrice.CaptureDate = updatedCrypto.LastUpdated;
            await historyPriceService.AddAsync(historyPrice);
                        
            // DELETE OLDER THAN 30 DAYS
            await DeleteHistoryPricesOlderThan30Days(updatedCrypto.Id, DateTime.Now.AddHours(-1));

            // COMMIT TO DB
            await historyPriceService.SaveChangesAsync();
        }
            

        private async Task UpdatePriceHistory(string cryptoId)
        {
            HttpResponseMessage response =
                await _client.GetAsync("coins/" + cryptoId + "/market_chart?vs_currency=usd&days=30&interval=hourly");
            
            if (response.IsSuccessStatusCode)
            {
                var results = response.Content.ReadAsStringAsync().Result;
                JObject jsonObject = JObject.Parse(results);
                JArray jsonArray = (JArray) jsonObject["prices"];

                if (jsonArray.Count > 0)
                {
                    // get DateTime of newest HistoryPrice record
                    DateTime timeLast;
                    try
                    {
                        timeLast = historyPriceService.GetDateTimeOfNewestHistoryPrice(cryptoId);
                    }
                    catch (Exception e)
                    {
                        Console.WriteLine(e.StackTrace);
                        timeLast = DateTime.Now.AddMonths(-DaysHistory);
                    }

                    await DeleteHistoryPricesOlderThan30Days(cryptoId, timeLast);

                    // for all values from given jsonArray which are newest than newest HistoryPrice i our local DB, create and save new entity to database
                    for (int i = 0; i < jsonArray.Count; i++)
                    {
                        DateTime dateTime =
                            UnixTimestampConverter.UnixTimeStampToDateTime(
                                Double.Parse(jsonArray[i][0].ToString().Substring(0, 10)));
                        if (dateTime > timeLast)
                        {
                            HistoryPrice historyPrice = new HistoryPrice();
                            historyPrice.Crypto = await cryptoService.GetCryptoByCryptoIdAsync(cryptoId);
                            historyPrice.CaptureDate = dateTime;
                            historyPrice.Price = float.Parse(jsonArray[i][1].ToString());
                            await historyPriceService.AddAsync(historyPrice);
                        }
                        Console.WriteLine("Creating new record");
                    }
                    // COMMIT TO DB
                    await historyPriceService.SaveChangesAsync();
                    Console.WriteLine("Saving changes");
                }
            }
        }
    }
}