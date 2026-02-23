using Application.Authentication.Google.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Google.Interface
{
    public interface IAuthServiceGoogle
    {
        Task<AuthResponseDtoGoogle> LoginWithGoogleAsync(string idToken);

    }
}
