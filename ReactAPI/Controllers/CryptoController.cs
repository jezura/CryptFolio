using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;
using ReactAPI.Services;

namespace ReactAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CryptoController : ControllerBase
    {
        private readonly CryptoService cryptoService;
        
        public CryptoController(CryptoService cryptoService)
        {
            this.cryptoService = cryptoService;
        }
        
        
        // GET: api/Crypto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Crypto>>> GetAllCryptos()
        {
            return await cryptoService.GetAllCryptosAsync();
        }
        
        // GET: api/Crypto/{cryptoId}
        [HttpGet("{cryptoId}")]
        public async Task<ActionResult<Crypto>> GetCryptoByCryptoId(string cryptoId)
        {
            return await cryptoService.GetCryptoByCryptoIdAsync(cryptoId);
        }
    }
}