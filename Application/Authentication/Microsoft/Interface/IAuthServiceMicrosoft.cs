using Application.Authentication.Microsoft.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Authentication.Microsoft.Interface
{
    public interface IAuthServiceMicrosoft
    {
        Task<AuthResponseDtoMicrosoft> LoginWithMicrosoftAsync(string idToken);
    }
}
