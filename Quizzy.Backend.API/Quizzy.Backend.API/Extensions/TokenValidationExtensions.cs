using Microsoft.IdentityModel.Tokens;
using Quizzy.Backend.API.DTOs.Auth.Responses;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Core.Interfaces;
using Quizzy.Backend.Infrastructure.Configuration;
using Quizzy.Backend.Infrastructure.Persistence.Repositories;
using Quizzy.Backend.Service.AuthServices.Dtos;
using Quizzy.Backend.Service.IServices;
using Quizzy.Backend.Service.Services;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Quizzy.Backend.API.Extensions
{
    public static class TokenValidationExtensions
    {
        public static async Task<AuthResponse?> TryValidateJwtToken(
   this HttpRequest request,
   IUserService userservice,
   IConfiguration configuration)
        {
            var authHeader = request.Headers["Authorization"].FirstOrDefault();

            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return null;

            var token = authHeader["Bearer ".Length..].Trim();

            var secret = configuration.GetJwtSecret();
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secret);

            try
            {
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;

                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                {
                    return null;
                }

                var asyncUser = await userservice.GetByIdAsync(userId);
                var user = asyncUser.Value;
                if (user == null)
                {
                    return null;
                }

                return new AuthResponse()
                {
                    AccessToken = token,
                    User = new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Role = user.Role
                    },

                    ExpiresAt = jwtToken.ValidTo
                };
            }
            catch (Exception)
            {
                return null;
            }
        }
        public static async Task<Guid?> GetUserIdByToken(
        this HttpRequest request,
        IConfiguration configuration)
        {
            var authHeader = request.Headers["Authorization"].FirstOrDefault();

            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return null;

            var token = authHeader["Bearer ".Length..].Trim();

            var secret = configuration.GetJwtSecret();
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secret);

            try
            {
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero
                };

                tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;
                var userIdClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;

                if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
                {
                    return null;
                }

                return userId;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
