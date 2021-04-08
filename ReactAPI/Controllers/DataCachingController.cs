using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using ReactAPI.Services;
using ReactAPI.Utils;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class DataCachingController : ControllerBase
	{

		private readonly HistoryPriceService historyPriceService;
		private static readonly string[] supportedCryptos = SupportedCryptos.GetSupportedCryptos();
		private IMemoryCache _memoryCache;
		private readonly DataCachingService dataCachingService;

		public DataCachingController(HistoryPriceService historyPriceService, IMemoryCache memoryCache, DataCachingService dataCachingService) {
			this.historyPriceService = historyPriceService;
			_memoryCache = memoryCache;
			this.dataCachingService = dataCachingService;
		}

		// GET: api/DataCaching/RenewCache
		[HttpGet("RenewCache")]
		public async Task<Boolean> UpdateCachedGraphsData()
		{
			await dataCachingService.UpdateCachedHistoryGraphUnix();
			await dataCachingService.UpdateCachedHistoryGraphDatetime();
			return true;
		}
	}
}