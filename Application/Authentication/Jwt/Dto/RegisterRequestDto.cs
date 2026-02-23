using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Jwt.Dto
{
    public class RegisterRequestDto
    {
        public string Nombres { get; set; } = string.Empty;

        public string ApellidoPaterno { get; set; } = string.Empty;

        public string? ApellidoMaterno { get; set; }

        public string? Nacionalidad { get; set; }

        public string? NroCelular { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public Guid TipoUsuarioId { get; set; }
    }
}
