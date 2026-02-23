using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Jwt.Dto
{
    public class LoginRequestDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        //public Guid TipoUsuarioId { get; set; }
    }
}
