using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using ReactAPI.Models;
using ReactAPI.Utils;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class HistoryPriceController : ControllerBase {
		private readonly CryptoDbContext _context;
		private static readonly string[] supportedCryptos = SupportedCryptos.GetSupportedCryptos();
		private IMemoryCache _memoryCache;

		public HistoryPriceController(CryptoDbContext context, IMemoryCache memoryCache) {
			_context = context;
			_memoryCache = memoryCache;
		}

		// GET: api/HistoryPrice/bitcoin
		[HttpGet("{cryptoId}")]
		public async Task<ActionResult<GraphUnix>> GetGraphUnixByCryptoId(string cryptoId) {
			List<HistoryPrice> historyPrices =
				await _context.HistoryPrices.Where(hp => hp.Crypto.Id == cryptoId)
					.OrderBy(d => d.CaptureDate)
					.ToListAsync();
			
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
		public async Task<ActionResult<GraphDateTime>> GetGraphDateTimeByCryptoId(string cryptoId) {
			List<HistoryPrice> historyPrices =
				await _context.HistoryPrices.Where(hp => hp.Crypto.Id == cryptoId)
					.OrderBy(d => d.CaptureDate)
					.ToListAsync();
			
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
			bool isCached = _memoryCache.TryGetValue("CachedGraphData", out List<GraphUnix> graphUnixList);
			if (!isCached)
			{
				graphUnixList = new List<GraphUnix>();
				foreach (var supportedCrypto in supportedCryptos)
				{
					List<HistoryPrice> historyPrices =
						await _context.HistoryPrices.Where(hp => hp.Crypto.Id == supportedCrypto)
							.OrderBy(d => d.CaptureDate)
							.ToListAsync();
			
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
				var cacheEntryOptions = new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromHours(1));
				_memoryCache.Set("CachedGraphData", graphUnixList, cacheEntryOptions);
			}
			return graphUnixList;
		}
		
		// GET: api/HistoryPrice/datetime/all
		[HttpGet("datetime/all")]
		public async Task<ActionResult<IEnumerable<GraphDateTime>>> GetGraphDateTimeForAllCryptos()
		{
			List<GraphDateTime> graphDateTimeList = new List<GraphDateTime>();
			
			foreach (var supportedCrypto in supportedCryptos)
			{
				List<HistoryPrice> historyPrices =
					await _context.HistoryPrices.Where(hp => hp.Crypto.Id == supportedCrypto)
						.OrderBy(d => d.CaptureDate)
						.ToListAsync();
				
				GraphDateTime graphDateTime = new GraphDateTime();
			
				float[] prices = new float[historyPrices.Count()];
				DateTime[] dateTimes = new DateTime[historyPrices.Count()];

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
			return graphDateTimeList;
		}
		
		
	}
}