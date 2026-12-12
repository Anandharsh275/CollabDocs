using CollabDocs.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace CollabDocs.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
    }
}
