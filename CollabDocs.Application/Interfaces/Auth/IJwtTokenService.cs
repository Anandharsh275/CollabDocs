using System;
using System.Collections.Generic;
using System.Text;

namespace CollabDocs.Application.Interfaces.Auth
{
    public interface IJwtTokenService
    {
        string GenerateToken(string userId,string email,string displayName);
    }
}
