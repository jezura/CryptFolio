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
        public async Task<ActionResult<IEnumerable<HistoryPrice>>> GetHistoryPrices()
        {
            return await _context.HistoryPrices.OrderBy(c => c.CurrencyType).ThenBy(d => d.CaptureDate).ToListAsync();
        }
        
        
        // GET: api/HistoryPrice/BTC
        [HttpGet("{currencyType}")]
        public async Task<ActionResult<IEnumerable<HistoryPrice>>> GetHistoryPricesByCurrencyType(string currencyType)
        {
            return await _context.HistoryPrices.Where(c => c.CurrencyType == currencyType).OrderBy(d => d.CaptureDate).ToListAsync();
        }
    }
}