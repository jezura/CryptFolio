using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using ReactAPI.Models;
using ReactAPI.Services;
using ReactAPI.Utils;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class HistoryPriceController : ControllerBase
	{

		private readonly HistoryPriceService historyPriceService;
		private static readonly string[] supportedCryptos = SupportedCryptos.GetSupportedCryptos();
		private IMemoryCache _memoryCache;
		private readonly DataCachingService dataCachingService;

		public HistoryPriceController(HistoryPriceService historyPriceService, IMemoryCache memoryCache, DataCachingService dataCachingService) {
			this.historyPriceService = historyPriceService;
			_memoryCache = memoryCache;
			this.dataCachingService = dataCachingService;
		}

		// GET: api/HistoryPrice/bitcoin
		[HttpGet("{cryptoId}")]
		public async Task<ActionResult<GraphUnix>> GetGraphUnixByCryptoId(string cryptoId)
		{
			List<HistoryPrice> historyPrices =
				await historyPriceService.GetAllHistoryPricesForCryptoIdOrderByCaptureDateAsync(cryptoId);
			
			GraphUnix graphUnix = new GraphUnix();
			
			double[][] prices = new double[historyPrices.Count][];
			
			for (int i = 0; i < historyPrices.Count; i++)
			{
				prices[i] = new double[2];
				prices[i][0] = historyPrices[i].Price;
				prices[i][1] = UnixTimestampConverter.DateTimeToUnixTimeStamp(historyPrices[i].CaptureDate);
			}

			graphUnix.CryptoId = cryptoId;
			graphUnix.Prices = prices;
			return graphUnix;
		}
		
		// GET: api/HistoryPrice/datetime/bitcoin
		[HttpGet("datetime/{cryptoId}")]
		public async Task<ActionResult<GraphDateTime>> GetGraphDateTimeByCryptoId(string cryptoId)
		{
			List<HistoryPrice> historyPrices =
				await historyPriceService.GetAllHistoryPricesForCryptoIdOrderByCaptureDateAsync(cryptoId);
			
			GraphDateTime graphDateTime = new GraphDateTime();
			
			float[] prices = new float[historyPrices.Count];
			DateTime[] dateTimes = new DateTime[historyPrices.Count];
			
			for (int i = 0; i < historyPrices.Count; i++)
			{
				prices[i] = historyPrices[i].Price;
				dateTimes[i] = historyPrices[i].CaptureDate;
			}

			graphDateTime.CryptoId = cryptoId;
			graphDateTime.Prices = prices;
			graphDateTime.DateTimes = dateTimes;
			return graphDateTime;
		}
		
		// GET: api/HistoryPrice/all
		[HttpGet("all")]
		public async Task<ActionResult<IEnumerable<GraphUnix>>> GetGraphUnixForAllCryptos()
		{
			bool isCached = _memoryCache.TryGetValue("HistoryGraphUnix", out List<GraphUnix> graphUnixList);
			if (!isCached)
			{
				await dataCachingService.UpdateCachedHistoryGraphUnix();
				
				if (_memoryCache.TryGetValue("HistoryGraphUnix", out List<GraphUnix> graphUnixListCached))
				{
					return graphUnixListCached;
				}
				else
				{
					return StatusCode(500);
				}
			}
			return graphUnixList;
		}
		
		// GET: api/HistoryPrice/datetime/all
		[HttpGet("datetime/all")]
		public async Task<ActionResult<IEnumerable<GraphDateTime>>> GetGraphDateTimeForAllCryptos()
		{
			bool isCached = _memoryCache.TryGetValue("HistoryGraphDatetime", out List<GraphDateTime> graphDatetimeList);
			if (!isCached)
			{
				await dataCachingService.UpdateCachedHistoryGraphDatetime();
				
				if (_memoryCache.TryGetValue("HistoryGraphDatetime", out List<GraphDateTime> graphDatetimeListCached))
				{
					return graphDatetimeListCached;
				}
				else
				{
					return StatusCode(500);
				}
			}
			return graphDatetimeList;
		}
	}
}