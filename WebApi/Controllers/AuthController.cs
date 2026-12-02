using Application.DTOs.auth;
using Domain.Models;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AppDbContext db, TokenService tokenService) : ControllerBase
{
    private readonly AppDbContext _db = db;
    private readonly TokenService _tokenService = tokenService;
    private readonly PasswordHasher<AppUser> _hasher = new();

    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Username and password are required." });
        }

        var username = request.Username.Trim();
        var exists = await _db.AppUsers.AnyAsync(x => x.Username == username);
        if (exists)
        {
            return Conflict(new { message = "User already exists." });
        }

        var user = new AppUser { Username = username };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);

        _db.AppUsers.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Registered successfully." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new { message = "Username and password are required." });
        }

        var username = request.Username.Trim();
        var user = await _db.AppUsers.FirstOrDefaultAsync(x => x.Username == username);
        if (user is null)
        {
            return Unauthorized(new { message = "Wrong username or password." });
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new { message = "Wrong username or password." });
        }

        return Ok(new AuthResponse { Token = _tokenService.CreateToken(user) });
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logged out. Delete the token on the client." });
    }
}
