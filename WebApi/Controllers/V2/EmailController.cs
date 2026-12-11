using Asp.Versioning;
using System.Net;
using Application.DTOs.Auth;
using Application.Interfaces;
using Application.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V2;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class EmailController(
    IEmailSender emailSender,
    ILogger<EmailController> logger) : ControllerBase
{
    [HttpPost("send")]
    [Authorize]
    public async Task<ApiResponse<string>> SendEmail(SendEmailRequest request)
    {
        logger.LogInformation("POST api/Email/send {date}", DateTime.Now);
        try
        {
            await emailSender.SendEmailAsync(request.To, request.Subject, request.Body);
            return new ApiResponse<string>(HttpStatusCode.OK, "Email sent!");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Email was not sent to {to}", request.To);
            Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            return new ApiResponse<string>(HttpStatusCode.InternalServerError, "Email was not sent.");
        }
    }
}