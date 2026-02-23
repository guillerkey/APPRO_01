using Application.Authentication.Google.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Google.Interface
{
    public interface IJwtService_
    {
        string GenerateToken(AuthUserDtoGoogle user);
    }
}
