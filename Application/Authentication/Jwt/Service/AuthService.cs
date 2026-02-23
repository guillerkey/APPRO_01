using Application.Authentication.Jwt.Dto;
using Application.Authentication.Jwt.Interface;
using Domain.Entities;

namespace Application.Authentication.Jwt.Service;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepositorio _usuarioRepositorio;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public AuthService(
        IUsuarioRepositorio usuarioRepositorio,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _usuarioRepositorio = usuarioRepositorio;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var usuarioExistente = await _usuarioRepositorio.ObtenerPorEmailAsync(request.Email);

        if (usuarioExistente != null)
            throw new Exception("El usuario ya existe.");

        var usuario = new Usuario
        {
            Nombres = request.Nombres,
            ApellidoPaterno = request.ApellidoPaterno,
            ApellidoMaterno = request.ApellidoMaterno,
            Nacionalidad = request.Nacionalidad,
            NroCelular = request.NroCelular,
            Email = request.Email,
            PasswordHash = _passwordHasher.Hash(request.Password),
            TipoUsuarioId = request.TipoUsuarioId
        };

        await _usuarioRepositorio.AgregarAsync(usuario);

        var authUser = new AuthUserDtoGoogle
        {
            Id = usuario.Id,
            Email = usuario.Email,
            TipoUsuario = usuario.TipoUsuarioId.ToString()
        };

        var token = _jwtService.GenerateToken(authUser);

        return new AuthResponseDto
        {
            Token = token,
            Email = usuario.Email,
            TipoUsuario = authUser.TipoUsuario
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var usuario = await _usuarioRepositorio.ObtenerPorEmailAsync(request.Email);

        if (usuario == null || !_passwordHasher.Verify(request.Password, usuario.PasswordHash))
            throw new Exception("Credenciales inválidas.");

        var authUser = new AuthUserDtoGoogle
        {
            Id = usuario.Id,
            Email = usuario.Email,
            TipoUsuario = usuario.TipoUsuarioId.ToString()
        };

        var token = _jwtService.GenerateToken(authUser);

        return new AuthResponseDto
        {
            Token = token,
            Email = usuario.Email,
            TipoUsuario = authUser.TipoUsuario
        };
    }
}
