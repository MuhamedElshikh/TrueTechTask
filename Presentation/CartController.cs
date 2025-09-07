using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstractions;
using Shared;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController(IServiceManager serviceManager ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCartById()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var basket = await serviceManager.CartServices.GetCartAsync(email);
            return Ok(basket ?? new CartDto(email));
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCart([FromBody] CartDto cart)
        {
            var updatedCart = await serviceManager.CartServices.UpdateCartAsync(cart);
            return Ok(updatedCart);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteCart()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            await serviceManager.CartServices.DeleteCartAsync(email);
            return NoContent();
        }
    }
}
