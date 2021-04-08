using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using ReactAPI.Models;
using ReactAPI.Utils;

namespace ReactAPI.Services
{
    public class DataCachingService
    {
        private IMemoryCache _memoryCache;
        private readonly HistoryPriceService historyPriceService;
        private static readonly string[] supportedCryptos = SupportedCryptos.GetSupportedCryptos();

        public DataCachingService(IMemoryCache memoryCache, HistoryPriceService historyPriceService)
        {
            _memoryCache = memoryCache;
            this.historyPriceService = historyPriceService;
        }

        public async Task UpdateCachedHistoryGraphUnix()
        {
            List<GraphUnix> graphUnixList = new List<GraphUnix>();
            foreach (var supportedCrypto in supportedCryptos)
            {
                List<HistoryPrice> historyPrices =
                    await historyPriceService
                        .GetAllHistoryPricesForCryptoIdOrderByCaptureDateAsync(supportedCrypto);

                GraphUnix graphUnix = new GraphUnix();

                double[][] prices = new double[historyPrices.Count][];

                for (int i = 0; i < historyPrices.Count; i++)
                {
                    prices[i] = new double[2];
                    prices[i][0] = historyPrices[i].Price;
                    prices[i][1] = UnixTimestampConverter.DateTimeToUnixTimeStamp(historyPrices[i].CaptureDate);
                }

                graphUnix.CryptoId = supportedCrypto;
                graphUnix.Prices = prices;
                graphUnixList.Add(graphUnix);
            }

            var cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromMinutes(90));
            _memoryCache.Set("HistoryGraphUnix", graphUnixList, cacheEntryOptions);
        }
        
        public async Task UpdateCachedHistoryGraphDatetime()
        {
            List<GraphDateTime> graphDateTimeList = new List<GraphDateTime>();
            foreach (var supportedCrypto in supportedCryptos)
            {
                List<HistoryPrice> historyPrices =
                    await historyPriceService.GetAllHistoryPricesForCryptoIdOrderByCaptureDateAsync(supportedCrypto);
				
                GraphDateTime graphDateTime = new GraphDateTime();
			
                float[] prices = new float[historyPrices.Count];
                DateTime[] dateTimes = new DateTime[historyPrices.Count];

                for (int i = 0; i < historyPrices.Count; i++)
                {
                    prices[i] = historyPrices[i].Price;
                    dateTimes[i] = historyPrices[i].CaptureDate;
                }
                graphDateTime.CryptoId = supportedCrypto;
                graphDateTime.Prices = prices;
                graphDateTime.DateTimes = dateTimes;
                graphDateTimeList.Add(graphDateTime);
            }
            
            var cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromMinutes(90));
            _memoryCache.Set("HistoryGraphDatetime", graphDateTimeList, cacheEntryOptions);
        }
    }
}