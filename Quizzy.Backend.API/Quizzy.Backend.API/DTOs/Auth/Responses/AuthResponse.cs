using Quizzy.Backend.API.DTOs.Teachers.Responses;
using Quizzy.Backend.Core.Entities;
using Quizzy.Backend.Service.AuthServices.Dtos;

namespace Quizzy.Backend.API.DTOs.Auth.Responses
{
    public class AuthResponse
    {
        public required string AccessToken { get; set; }
        public required UserDto User { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
