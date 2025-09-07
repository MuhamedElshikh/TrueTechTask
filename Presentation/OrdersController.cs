using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstractions;
using Shared;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController(IServiceManager serviceManager) : ControllerBase
    {
        [HttpPost("create")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrderResultDto))]
        public async Task<IActionResult> CreateOrders(OrderRequestDto request)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);

            var result = await serviceManager.OrderServices.CreateOrderAsync(request, email);
            return Ok(result);
        }
        [HttpGet] 
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<OrderResultDto>))]

        public async Task<IActionResult> GetOrdersForUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var orders = await serviceManager.OrderServices.GetOrdersByUserEmailAsync(email);
            return Ok(orders);
        }

        [HttpGet("{id}")] 
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrderResultDto))]

        public async Task<IActionResult> GetOrderByIdForUser(Guid id)
        {
            
            var order = await serviceManager.OrderServices.GetOrderByIdAsync(id);
            return Ok(order);
        }


    }
}
