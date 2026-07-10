using ContractApprovalBE.Data;
using ContractApprovalBE.Dtos;
using ContractApprovalBE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractApprovalBE.Controllers;

[ApiController]
[Route("api/audit-logs")]
public class AuditLogsController(ApplicationDbContext dbContext, IAuditLogger auditLogger) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] int take = 100, [FromQuery] int? contractId = null, [FromQuery] string? result = null, [FromQuery] string? action = null)
    {
        take = Math.Clamp(take, 1, 500);
        var username = User.Identity?.Name ?? "anonymous";
        using var audit = auditLogger.BeginScope(
            "GetAuditLogs",
            "LIST_AUDIT_LOGS",
            username,
            requestBodySummary: $"Take={take}; ContractId={contractId}; Result={result}; Action={action}");

        var query = dbContext.AuditLogs.AsNoTracking();

        if (contractId.HasValue)
        {
            query = query.Where(auditLog => auditLog.ContractId == contractId.Value);
        }

        if (!string.IsNullOrWhiteSpace(result))
        {
            query = query.Where(auditLog => auditLog.Result == result);
        }

        if (!string.IsNullOrWhiteSpace(action))
        {
            query = query.Where(auditLog => auditLog.Action == action);
        }

        var auditLogs = query
            .OrderByDescending(auditLog => auditLog.Timestamp)
            .Take(take)
            .Select(auditLog => new AuditLogResponse
            {
                Id = auditLog.Id,
                Timestamp = auditLog.Timestamp,
                CorrelationId = auditLog.CorrelationId,
                FunctionName = auditLog.FunctionName,
                Action = auditLog.Action,
                Username = auditLog.Username,
                ContractId = auditLog.ContractId,
                OldStatus = auditLog.OldStatus,
                NewStatus = auditLog.NewStatus,
                RequestBodySummary = auditLog.RequestBodySummary,
                Result = auditLog.Result,
                ErrorMessage = auditLog.ErrorMessage,
                DurationMs = auditLog.DurationMs,
                CreatedAt = auditLog.CreatedAt
            })
            .ToList();

        auditLogger.Success(audit, message: $"Count={auditLogs.Count}");
        return Ok(auditLogs);
    }
}
