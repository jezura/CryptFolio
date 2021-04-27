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
        private readonly FavoriteCryptoService favoriteCryptoService;
        private readonly UserService userService;
        
        public CryptoController(CryptoService cryptoService, FavoriteCryptoService favoriteCryptoService, UserService userService)
        {
            this.cryptoService = cryptoService;
            this.favoriteCryptoService = favoriteCryptoService;
            this.userService = userService;
        }
        
        
        // GET: api/Crypto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Crypto>>> GetAllCryptos()
        {
            return await cryptoService.GetAllCryptosAsync();
        }
        
        // GET: api/Crypto/withFavorites
        [Authorize]
        [HttpGet("withFavorites")]
        public async Task<ActionResult<IEnumerable<CryptoWithFavorite>>> GetAllCryptosWithFavorites()
        {
            var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
            List<Crypto> cryptos = await cryptoService.GetAllCryptosAsync();
            List<CryptoWithFavorite> cryptoWithFavoriteList = new List<CryptoWithFavorite>();
            
            List<UserFavoriteCrypto> userFavoriteCryptos =
                await favoriteCryptoService.GetUserFavoriteCryptosByUserAsync(user);

            foreach (var crypto in cryptos)
            {
                bool isFavorite = false;
                foreach (var ufc in userFavoriteCryptos)
                {
                    if (ufc.CryptoId.Equals(crypto.Id))
                    {
                        isFavorite = true;
                    }
                }
                CryptoWithFavorite cws = new CryptoWithFavorite(crypto, isFavorite);
                cryptoWithFavoriteList.Add(cws);
            }
            return cryptoWithFavoriteList;
        }
        
        // GET: api/Crypto/{cryptoId}
        [HttpGet("{cryptoId}")]
        public async Task<ActionResult<Crypto>> GetCryptoByCryptoId(string cryptoId)
        {
            return await cryptoService.GetCryptoByCryptoIdAsync(cryptoId);
        }
    }
}