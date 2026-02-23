using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Google.Dto
{
    public class AuthResponseDtoGoogle
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string TipoUsuario { get; set; } = string.Empty;
    }
}
