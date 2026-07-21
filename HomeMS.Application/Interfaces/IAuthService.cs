namespace HomeMS.Application.Interfaces;

public interface IAuthService
{
    string GenerateJwtToken(Guid userId, string email, string cccd);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hashedPassword);
}