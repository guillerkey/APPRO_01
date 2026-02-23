using System.ComponentModel.DataAnnotations;

namespace Domain.Entities
{
    public class Usuario
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? ApellidoMaterno { get; set; }

        [MaxLength(100)]
        public string? Nacionalidad { get; set; }

        [MaxLength(20)]
        public string? NroCelular { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public Guid TipoUsuarioId { get; set; }
        public TipoUsuario TipoUsuario { get; set; } = null!;

        public ICollection<MembresiaUsuario> MembresiaUsuario { get; set; } = new List<MembresiaUsuario>();

    }
}
