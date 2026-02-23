using Domain.Entities;

namespace Application.Authentication.Jwt.Interface;

public interface IUsuarioRepositorio
{
    Task<Usuario?> ObtenerPorEmailAsync(string email);

    Task<Usuario?> ObtenerPorIdAsync(Guid id);

    Task AgregarAsync(Usuario usuario);
}
