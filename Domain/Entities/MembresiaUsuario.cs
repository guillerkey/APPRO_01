namespace Domain.Entities;

public class MembresiaUsuario
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public Guid MembresiaId { get; set; }
    public Membresia Membresia { get; set; } = null!;

    public bool Vigente { get; set; } = true;
}
