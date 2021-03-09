using System.Collections;
using System.Collections.Generic;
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
    }
}