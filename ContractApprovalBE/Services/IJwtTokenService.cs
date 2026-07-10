using System.Security.Claims;

namespace ContractApprovalBE.Services;

public interface IJwtTokenService
{
    string GenerateToken(string username);
    ClaimsPrincipal? ValidateToken(string token);
}
