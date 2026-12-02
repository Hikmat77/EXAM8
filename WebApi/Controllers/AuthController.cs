using Application.DTOs.Auth;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(ApplicationDbContext db, TokenService tokenService) : ControllerBase
{
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        await using var transaction = await db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable);
        if (await db.AppUsers.AnyAsync(user => user.Username == username))
            return Conflict(new { message = "User already exists." });

        var isFirstUser = !await db.AppUsers.AnyAsync();
        var user = new AppUser { Username = username, Role = isFirstUser ? "Admin" : "User" };
        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
        db.AppUsers.Add(user);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Registered successfully.",
            role = user.Role
        });
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var username = request.Username.Trim().ToLowerInvariant();
        var user = await db.AppUsers.FirstOrDefaultAsync(candidate => candidate.Username == username);
        if (user is null ||
            _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) ==
            PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Wrong username or password." });

        return Ok(new AuthResponse(tokenService.CreateToken(user), user.Role));
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout() =>
        Ok(new { message = "Logged out. Delete the token on the client." });
}
