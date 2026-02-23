using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Microsoft.Dto
{
    public class AuthResponseDtoMicrosoft
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string TipoUsuario { get; set; } = string.Empty;
    }
}
