using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Jwt
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        [Authorize]
        [HttpGet("secure")]
        public IActionResult Secure()
        {
            return Ok("Acceso autorizado correctamente ✅");
        }

        [HttpGet("public")]
        public IActionResult Public()
        {
            return Ok("Endpoint público");
        }
    }
}
