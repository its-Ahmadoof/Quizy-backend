
namespace Quizzy.Backend.Service.Auth_Service.TokenGenerator;

public interface IJwtTokenGenerator
{
    string GenerateAccessToken(Guid userId, string phoneNumber, string role, string? email = null);
    string GenerateRefreshToken();
}
