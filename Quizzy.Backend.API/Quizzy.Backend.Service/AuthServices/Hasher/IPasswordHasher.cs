namespace Quizzy.Backend.Service.Auth_Service.Hasher;
public interface IPasswordHasher
{
    public string HashPassword(string password);
    public bool VerifyHashedPassword(string hashedPassword, string providedPassword);
}
