using System.Net;
using Application.DTOs.auth;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1;

[ApiController]
[Authorize]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/email")]
public class EmailController(
    IEmailSender emailSender,
    ILogger<EmailController> logger) : ControllerBase
{
    [HttpPost("send")]
    public async Task<ApiResponse<string>> SendEmail(SendEmailRequest request)
    {
        logger.LogInformation("POST api/email/send {date}", DateTime.Now);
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