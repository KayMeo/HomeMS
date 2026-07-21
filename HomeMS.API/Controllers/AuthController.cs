using Microsoft.AspNetCore.Mvc;
using HomeMS.Infrastructure.Data;
using HomeMS.Application.Interfaces;

namespace HomeMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IAuthService _authService;

    public AuthController(AppDbContext context, IAuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        // 1. Check if the email or CCCD is already taken
        if (_context.Users.Any(u => u.Email == request.Email))
        {
            return BadRequest(new { message = "Email is already registered." });
        }

        if (_context.Users.Any(u => u.Cccd == request.Cccd))
        {
            return BadRequest(new { message = "CCCD number is already registered." });
        }

        // 2. Map the request to your User entity
        var newUser = new HomeMS.Domain.Entities.User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            // IN PRODUCTION: Hash this password! For tonight's quick test, we'll store the string.
            PasswordHash = _authService.HashPassword(request.Password),
            Cccd = request.Cccd,
            Phone = request.Phone,
            Dob = request.Dob
        };

        // 3. Save to PostgreSQL
        _context.Users.Add(newUser);
        _context.SaveChanges();

        return Ok(new { message = "User registered successfully!", userId = newUser.Id });
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);
        if (user == null) return Unauthorized(new { message = "Invalid email or password." });

        var isPasswordValid = _authService.VerifyPassword(request.Password, user.PasswordHash);
        if (!isPasswordValid) 
            return Unauthorized(new { message = "Invalid email or password." });

        var token = _authService.GenerateJwtToken(user.Id, user.Email, user.Cccd);

        return Ok(new { 
            token, 
            user = new { user.Id, user.Name, user.Email }   
        });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logged out successfully." });
    }
}

public class RegisterRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Cccd { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime Dob { get; set; }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
} 