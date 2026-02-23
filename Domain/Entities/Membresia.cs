namespace Domain.Entities;

public class Membresia
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Nombre { get; set; } = string.Empty;

    public decimal Valor { get; set; }

    public string Moneda { get; set; } = "USD";

    public bool Vigente { get; set; } = true;

    // Relación
    public ICollection<MembresiaUsuario> MembresiaUsuario { get; set; } = new List<MembresiaUsuario>();
}
