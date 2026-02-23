namespace Domain.Entities;

public class TipoUsuario
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Tipo { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public bool Vigente { get; set; } = true;

    // Relación
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}
