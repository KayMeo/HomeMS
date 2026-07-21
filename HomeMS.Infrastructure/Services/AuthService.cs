using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using HomeMS.Application.Interfaces;
using BCryptNet = BCrypt.Net.BCrypt;

namespace HomeMS.Infrastructure.Services;

public class AuthService : IAuthService{
    private readonly string _secretKey = "YourSuperSecret256BitKeyForHomeMS2026ExtraCharacters";

    public string GenerateJwtToken(Guid userId, string email, string cccd)
    {
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secretKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim("CCCD", cccd) 
            }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string HashPassword(string password)
    {
        // BCrypt automatically handles generating a unique secure salt per password
        return BCryptNet.HashPassword(password);
    }

    // Compare raw login password against the stored database hash
    public bool VerifyPassword(string password, string hashedPassword)
    {
        return BCryptNet.Verify(password, hashedPassword);
    }
}