using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstractions;
using Shared;

namespace Presentation
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IServiceManager serviceManager) : ControllerBase
    {
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(UserResultDto))]
       
        public async Task<IActionResult> Login([FromBody]LoginDto loginDto)
        {
            var result = await serviceManager.AuthServices.LoginAsync(loginDto);
            return Ok(result);
        }
        [HttpPost("register")]
        public async Task<IActionResult> register(RegisterDto registerDto)
        {
            var result = await serviceManager.AuthServices.RegisterAsync(registerDto);
            return Ok(result);
        }

    }
}
