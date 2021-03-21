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
        public async Task<ActionResult<IEnumerable<ActualPriceLight>>> GetActualPrices()
        {
            var actualLightPrices = new List<ActualPriceLight>();
            List<ActualPrice> actualPrices =  await _context.ActualPrices.ToListAsync();
            foreach(var ap in actualPrices){
                ActualPriceLight apl = new ActualPriceLight();
                apl.Price = ap.Price;
                apl.LastUpdated = ap.LastUpdated;
                apl.CurrencyType = ap.CurrencyType;
                actualLightPrices.Add(apl);
            }
            return actualLightPrices;
        }
        
        // GET: api/ActualPrice/BTC
        [HttpGet("{currencyType}")]
        public ActionResult<ActualPriceLight> GetActualPrice(string currencyType)
        {
            var actualPrice = _context.ActualPrices.FirstOrDefault(c => c.CurrencyType == currencyType);
            ActualPriceLight acl = new ActualPriceLight();
            acl.Price = actualPrice.Price;
            acl.CurrencyType = actualPrice.CurrencyType;
            acl.LastUpdated = acl.LastUpdated;
            return acl;
        }
    }
}