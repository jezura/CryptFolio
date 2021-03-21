using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReactAPI.models;

namespace ReactAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HistoryPriceController : ControllerBase
    {
        private readonly CryptoDbContext _context;
        
        public HistoryPriceController(CryptoDbContext context)
        {
            _context = context;
        }
        
        
        // GET: api/HistoryPrice
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HistoryPriceLight>>> GetHistoryPrices()
        {
            var historyLightPrices = new List<HistoryPriceLight>();
            var historyPrices = new List<HistoryPrice>();
            historyPrices = await _context.HistoryPrices.OrderBy(c => c.CurrencyType).ThenBy(d => d.CaptureDate)
                .ToListAsync();
            foreach(var hp in historyPrices){
                HistoryPriceLight hpl = new HistoryPriceLight();
                hpl.Price = hp.Price;
                hpl.CaptureDate = hp.CaptureDate;
                hpl.CurrencyType = hp.CurrencyType;
                historyLightPrices.Add(hpl);
            }
            return historyLightPrices;
        }
        
        
        // GET: api/HistoryPrice/BTC
        [HttpGet("{currencyType}")]
        public async Task<ActionResult<IEnumerable<HistoryPriceLight>>> GetHistoryPricesByCurrencyType(string currencyType)
        {
            var historyLightPrices = new List<HistoryPriceLight>();
            var historyPrices = new List<HistoryPrice>();
            
            historyPrices =  await _context.HistoryPrices.Where(c => c.CurrencyType == currencyType).OrderBy(d => d.CaptureDate).ToListAsync();
            foreach(var hp in historyPrices){
                HistoryPriceLight hpl = new HistoryPriceLight();
                hpl.Price = hp.Price;
                hpl.CaptureDate = hp.CaptureDate;
                hpl.CurrencyType = hp.CurrencyType;
                historyLightPrices.Add(hpl);
            }
            return historyLightPrices;
        }
    }
}