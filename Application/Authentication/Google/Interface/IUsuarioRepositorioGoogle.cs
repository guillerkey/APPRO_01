using Domain.Entities;

namespace Application.Authentication.Google.Interface;

public interface IUsuarioRepositorioGoogle
{
    Task<Usuario?> ObtenerPorEmailAsync(string email);

    Task<Usuario?> ObtenerPorIdAsync(Guid id);

    Task AgregarAsync(Usuario usuario);
}
