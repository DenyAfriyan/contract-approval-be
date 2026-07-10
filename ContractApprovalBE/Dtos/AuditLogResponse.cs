namespace ContractApprovalBE.Dtos;

public class AuditLogResponse
{
    public long Id { get; set; }
    public DateTime Timestamp { get; set; }
    public string? CorrelationId { get; set; }
    public string FunctionName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public int? ContractId { get; set; }
    public string? OldStatus { get; set; }
    public string? NewStatus { get; set; }
    public string? RequestBodySummary { get; set; }
    public string Result { get; set; } = string.Empty;
    public string? ErrorMessage { get; set; }
    public long DurationMs { get; set; }
    public DateTime CreatedAt { get; set; }
}
