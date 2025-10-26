using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Server.Models;
using Server.Services;
using System.Reflection.Metadata.Ecma335;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : Controller
    {
        private readonly AuthServices _authServices;

        public AuthController (AuthServices authServices)
        {
            _authServices = authServices;
        }

        [HttpPost("login")]
        public async Task<ActionResult<Loginresponse>> Login([FromBody] Loginrequest request)
        {
            var result = await _authServices.LoginAsync(request.username, request.password);
            if (result.success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        
    }
}
