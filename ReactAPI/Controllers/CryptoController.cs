using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;

namespace ReactAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CryptoController : ControllerBase
    {
        private readonly CryptoDbContext _context;
        
        public CryptoController(CryptoDbContext context)
        {
            _context = context;
        }
        
        
        // GET: api/Crypto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Crypto>>> GetAllCryptos()
        {
            return await _context.Cryptos.ToListAsync();
        }
        
        // GET: api/Crypto/bitcoin
        [HttpGet("{cryptoId}")]
        public async Task<ActionResult<Crypto>> GetCryptoByCryptoId(string cryptoId)
        {
            return await _context.Cryptos.FirstOrDefaultAsync(c => c.Id == cryptoId);
        }
    }
}