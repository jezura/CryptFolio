using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using ReactAPI.Models;

namespace ReactAPI.Controllers {
	[Route("api/[controller]")]
	[ApiController]
	public class HistoryPriceController : ControllerBase {
		private readonly CryptoDbContext _context;

		public HistoryPriceController(CryptoDbContext context) {
			_context = context;
		}


		// GET: api/HistoryPrice
		[HttpGet]
		public async Task<ActionResult<IEnumerable<HistoryPrice>>> GetAllHistoryPrices() {
			return await _context.HistoryPrices.ToListAsync();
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
				prices[i][1] = DateTimeToUnixTimeStamp(historyPrices[i].CaptureDate);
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
		
		public static double DateTimeToUnixTimeStamp(DateTime dateTime)
		{
			// Unix timestamp is seconds past epoch
			DateTime date = new DateTime(1970,1,1,0,0,0,0,DateTimeKind.Utc);
			return (dateTime - date).TotalSeconds;
		}
	}
}