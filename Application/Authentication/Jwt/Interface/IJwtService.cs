using Application.Authentication.Jwt.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Jwt.Interface
{
    public interface IJwtService
    {
        string GenerateToken(AuthUserDtoGoogle user);
    }
}
