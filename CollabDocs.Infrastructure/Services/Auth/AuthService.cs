using CollabDocs.Application.Interfaces.Auth;
using CollabDocs.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Text;
using CollabDocs.Application.DTOs.Auth;
using CollabDocs.Application.Interfaces.Auth;
using CollabDocs.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace CollabDocs.Infrastructure.Services.Auth
{
    public class AuthService:IAuthService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthService(UserManager<ApplicationUser> userManager, IJwtTokenService jwtTokenService)
        {
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
        }
        public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);
            if (existingUser != null)
            {
                throw new InvalidOperationException("Email is already in use.");
            }
            var user=new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                DisplayName = request.DisplayName
            };
            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"User creation failed: {errors}");
            }
            var token = _jwtTokenService.GenerateToken(user.Id.ToString(), user.Email, user.DisplayName);
            return new AuthResponse
            {
                Token = token,
                DisplayName = user.DisplayName,
                Email = user.Email,
                ExpiresAt = DateTime.UtcNow.AddHours(1) // Set the expiration time as needed
            };
        }

        public async Task<AuthResponse>LoginAsync(LoginRequest request)
        {
            var user=await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }
            var isPasswordValid=await _userManager.CheckPasswordAsync(user, request.Password);
            if(!isPasswordValid)
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }
            var token=_jwtTokenService.GenerateToken(user.Id.ToString(), user.Email, user.DisplayName);
            return new AuthResponse
            {
                Token = token,
                DisplayName = user.DisplayName,
                Email = user.Email,
                ExpiresAt = DateTime.UtcNow.AddHours(1) // Set the expiration time as needed
            };
        }

    }
}
