using Application.Authentication.Google.Dto;
using Application.Authentication.Google.Interface;
using Application.Authentication.Jwt.Interface;
using Application.Authentication.Jwt.Dto;
using Google.Apis.Auth;

namespace Application.Authentication.Google.Service;

public class AuthServiceGoogle : IAuthServiceGoogle
{
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly IJwtService _jwtService;
    private readonly string _googleClientId;

    public AuthServiceGoogle(
        IUsuarioRepositorio usuarioRepositorio,
        IJwtService jwtService,
        string googleClientId)
    {
        _usuarioRepositorio = usuarioRepositorio;
        _jwtService = jwtService;
        _googleClientId = googleClientId;
    }

    public async Task<AuthResponseDtoGoogle> LoginWithGoogleAsync(string idToken)
    {
        // 🔐 VALIDAR TOKEN + AUDIENCE
        var settings = new GoogleJsonWebSignature.ValidationSettings()
        {
            Audience = new[] { _googleClientId }
        };

        var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, settings);

        var usuario = await _usuarioRepositorio.ObtenerPorEmailAsync(payload.Email);

        if (usuario == null)
            throw new Exception("El usuario no existe en el sistema.");

        var authUser = new Jwt.Dto.AuthUserDtoGoogle
        {
            Id = usuario.Id,
            Email = usuario.Email,
            TipoUsuario = usuario.TipoUsuarioId.ToString()
        };

        var token = _jwtService.GenerateToken(authUser);

        return new AuthResponseDtoGoogle
        {
            Token = token,
            Email = usuario.Email,
            TipoUsuario = authUser.TipoUsuario
        };
    }
}
