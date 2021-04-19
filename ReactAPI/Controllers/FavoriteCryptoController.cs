using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ReactAPI.Models;
using ReactAPI.Services;

namespace ReactAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoriteCryptoController : ControllerBase
    {
        private readonly FavoriteCryptoService favoriteCryptoService;
        private readonly UserService userService;
        
        public FavoriteCryptoController(FavoriteCryptoService favoriteCryptoService, UserService userService)
        {
            this.favoriteCryptoService = favoriteCryptoService;
            this.userService = userService;
        }

        // GET: api/FavoriteCrypto/user
        [Authorize]
        [HttpGet("user")]
        public async Task<ActionResult<IEnumerable<UserFavoriteCrypto>>> GetUserFavoriteCryptosByUser()
        {
            var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
            return await favoriteCryptoService.GetUserFavoriteCryptosByUserAsync(user);
        }
        
        // POST: api/FavoriteCrypto/add
        [Authorize]
        [HttpPost] 
        [Route("add")]
        public async Task<IActionResult> AddFavoriteCrypto([FromBody] UserFavoriteCrypto userFavoriteCrypto) {
            if (!ModelState.IsValid) 
                return BadRequest(ModelState);
			
            var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
            userFavoriteCrypto.User = user;

            try
            {
                await favoriteCryptoService.SaveUserFavoriteCryptoAsync(userFavoriteCrypto);
            }
            catch (DbUpdateException)
            {
                return BadRequest("Error, cannot add to favorite. Crypto is already in favorites or has unknown crypto id.");
            }
            return Ok(new {msg = "Crypto successfully added to favorites."});
        }
        
        // POST: api/FavoriteCrypto/delete
        [Authorize]
        [HttpPost] 
        [Route("delete")]
        public async Task<IActionResult> DeleteCryptoFromFavorite([FromBody] UserFavoriteCrypto userFavoriteCrypto) {
            if (!ModelState.IsValid) 
                return BadRequest(ModelState);
			
            var user = await userService.GetUserByUsernameAsync(HttpContext.User.Identity?.Name);
            userFavoriteCrypto.User = user;

            try
            {
                await favoriteCryptoService.DeleteUserFavoriteCryptoAsync(userFavoriteCrypto);
            }
            catch (DbUpdateConcurrencyException)
            {
                return BadRequest("Selected crypto was not found in favorites - no action performed.");
            }

            return Ok(new {msg = "Crypto successfully removed from favorites."});
        }
    }
}