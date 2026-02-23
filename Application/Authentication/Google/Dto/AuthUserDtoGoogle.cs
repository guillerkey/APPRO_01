namespace Application.Authentication.Google.Dto;

public class AuthUserDtoGoogle
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string TipoUsuario { get; set; } = string.Empty;
}
