using Application.Authentication.Jwt.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Jwt.Interface
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);
        Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
    }
}
