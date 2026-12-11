using Asp.Versioning;
using System.Net;
using Application.DTOs.Auth;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApi.Services;

namespace WebApi.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/auth")]
public class AuthController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    TokenService tokenService,
    IEmailSender emailSender,
    IConfiguration configuration) : ControllerBase
{
    // POST /auth/register  (username = email)
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var email = request.Username.Trim().ToLowerInvariant();
        var user = new AppUser
        {
            UserName = email,
            Email = email,
            FullName = request.FullName
        };
        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(error => error.Code is "DuplicateUserName" or "DuplicateEmail"))
                return Conflict(new { message = "User already exists." });

            return BadRequest(new
            {
                errors = result.Errors.Select(error => error.Description)
            });
        }

        var roleResult = await userManager.AddToRoleAsync(user, "User");
        if (!roleResult.Succeeded)
        {
            var errors = string.Join(", ", roleResult.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Could not assign the default user role: {errors}");
        }

        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Registered successfully.",
            role = "User"
        });
    }

    // POST /auth/login
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var user = await userManager.FindByNameAsync(request.Username.Trim().ToLowerInvariant());
        if (user is null)
            return Unauthorized(new { message = "Wrong username or password." });

        var result = await signInManager.CheckPasswordSignInAsync(
            user, request.Password, lockoutOnFailure: true);
        if (result.IsLockedOut)
            return StatusCode(423, new { message = "Account is locked. Try again later." });

        if (!result.Succeeded)
            return Unauthorized(new { message = "Wrong username or password." });

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateToken(user, roles);
        return Ok(new AuthResponse(token, roles.FirstOrDefault() ?? "User"));
    }

    // POST /auth/logout
    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout() =>
        Ok(new { message = "Logged out. Delete the token on the client." });

    // POST /auth/forgot-password
    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        const string sameResponse = "If that email exists, a reset link has been sent.";

        var user = await userManager.FindByEmailAsync(request.Email.Trim());
        if (user is null)
            return Ok(new { message = sameResponse });

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var encoded = WebUtility.UrlEncode(token);
        var frontendBaseUrl = configuration["Frontend:BaseUrl"];
        var resetLink = $"{frontendBaseUrl}/reset-password?userId={user.Id}&token={encoded}";

        await emailSender.SendEmailAsync(
            user.Email!,
            "Reset your password",
            $"Click here to reset your password: <a href=\"{resetLink}\">{resetLink}</a>");

        return Ok(new { message = sameResponse });
    }

    // POST /auth/reset-password
    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
            return BadRequest(new { message = "Invalid request." });

        var result = await userManager.ResetPasswordAsync(
            user, request.Token, request.NewPassword);
        if (!result.Succeeded)
            return BadRequest(new
            {
                errors = result.Errors.Select(error => error.Description)
            });

        return Ok(new { message = "Password has been reset successfully." });
    }
}