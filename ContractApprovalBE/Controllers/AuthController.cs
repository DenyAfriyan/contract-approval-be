using ContractApprovalBE.Dtos;
using ContractApprovalBE.Models;
using ContractApprovalBE.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ContractApprovalBE.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    UserManager<ApplicationUser> userManager,
    IJwtTokenService jwtTokenService,
    IAuditLogger auditLogger) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        using var audit = auditLogger.BeginScope(
            "Login",
            "LOGIN",
            request.Email,
            requestBodySummary: $"Email={request.Email}");

        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
        {
            const string errorMessage = "Invalid email or password.";
            auditLogger.Failed(audit, errorMessage);
            return Unauthorized(new { message = errorMessage });
        }

        var token = jwtTokenService.GenerateToken(user.Email ?? request.Email);
        auditLogger.Success(audit, message: "JWT issued");

        return Ok(new { token });
    }
}
