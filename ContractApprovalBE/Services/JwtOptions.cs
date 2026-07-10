namespace ContractApprovalBE.Services;

public class JwtOptions
{
    public string Issuer { get; set; } = "ContractApprovalBE";
    public string Audience { get; set; } = "ContractApprovalClient";
    public string Secret { get; set; } = "c0ntr4ct-4ppr0v4l-s3cr3t";
    public int ExpiryMinutes { get; set; } = 60;
}
