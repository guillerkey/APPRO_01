using Application.Authentication.Google.Interface;
using Application.Authentication.Google.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers.Google;

[ApiController]
[Route("api/auth/google")]
public class AuthControllerGoogle : ControllerBase
{
    private readonly IAuthServiceGoogle _authService;

    public AuthControllerGoogle(IAuthServiceGoogle authService)
    {
        _authService = authService;
    }

    [HttpPost]
    public async Task<IActionResult> LoginWithGoogle([FromBody] LoginDtoGoogle request)
    {
        try
        {
            var result = await _authService.LoginWithGoogleAsync(request.IdToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return Unauthorized(new { mensaje = ex.Message });
        }
    }
}

