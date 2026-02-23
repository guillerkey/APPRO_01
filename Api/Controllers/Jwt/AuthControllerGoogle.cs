using Application.Authentication.Google.Dto;
using Application.Authentication.Google.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Jwt;

[ApiController]
[Route("api/[controller]")]
public class AuthControllerGoogle : ControllerBase
{
    private readonly IAuthServiceGoogle _authServiceGoogle;

    public AuthControllerGoogle(IAuthServiceGoogle authServiceGoogle)
    {
        _authServiceGoogle = authServiceGoogle;
    }

    [HttpPost("google")]
    public async Task<IActionResult> GoogleLogin([FromBody] LoginDtoGoogle model)
    {
        try
        {
            var result = await _authServiceGoogle.LoginWithGoogleAsync(model.IdToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
        }
    }
}