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
    public class ActualPriceController : ControllerBase
    {
        private readonly CryptoDbContext _context;
        
        public ActualPriceController(CryptoDbContext context)
        {
            _context = context;
        }
        
        
        // GET: api/ActualPrice
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActualPrice>>> GetActualPrices()
        {
            return await _context.ActualPrices.ToListAsync();
        }
        
        // GET: api/ActualPrice/BTC
        [HttpGet("{currencyType}")]
        public ActionResult<ActualPrice> GetActualPrice(string currencyType)
        {
            var actualPrice = _context.ActualPrices.FirstOrDefault(c => c.CurrencyType == currencyType);

            return actualPrice;
        }
    }
}