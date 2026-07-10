using System.Diagnostics;
using ContractApprovalBE.Data;
using ContractApprovalBE.Models;

namespace ContractApprovalBE.Services;

public interface IAuditLogger
{
    IDisposable BeginScope(
        string functionName,
        string action,
        string username,
        int? contractId = null,
        string? oldStatus = null,
        string? newStatus = null,
        string? requestBodySummary = null);

    void Success(IDisposable scope, int? contractId = null, string? oldStatus = null, string? newStatus = null, string? message = null);
    void Failed(IDisposable scope, string errorMessage, int? contractId = null, string? oldStatus = null, string? newStatus = null);
}

public class AuditLogger(ILogger<AuditLogger> logger, ApplicationDbContext dbContext) : IAuditLogger
{
    public IDisposable BeginScope(
        string functionName,
        string action,
        string username,
        int? contractId = null,
        string? oldStatus = null,
        string? newStatus = null,
        string? requestBodySummary = null)
    {
        var scope = new AuditScope(functionName, action, username, contractId, oldStatus, newStatus, requestBodySummary);

        logger.LogInformation(
            "AuditStart Timestamp={Timestamp:o} Function={FunctionName} Action={Action} User={Username} ContractId={ContractId} OldStatus={OldStatus} NewStatus={NewStatus} RequestBody={RequestBodySummary}",
            scope.Timestamp,
            scope.FunctionName,
            scope.Action,
            scope.Username,
            scope.ContractId,
            scope.OldStatus,
            scope.NewStatus,
            scope.RequestBodySummary);

        return scope;
    }

    public void Success(IDisposable scope, int? contractId = null, string? oldStatus = null, string? newStatus = null, string? message = null)
    {
        var auditScope = (AuditScope)scope;

        logger.LogInformation(
            "AuditEnd Timestamp={Timestamp:o} Function={FunctionName} Action={Action} User={Username} ContractId={ContractId} OldStatus={OldStatus} NewStatus={NewStatus} RequestBody={RequestBodySummary} Result=Success Message={Message} DurationMs={DurationMs}",
            DateTime.Now,
            auditScope.FunctionName,
            auditScope.Action,
            auditScope.Username,
            contractId ?? auditScope.ContractId,
            oldStatus ?? auditScope.OldStatus,
            newStatus ?? auditScope.NewStatus,
            auditScope.RequestBodySummary,
            message,
            auditScope.ElapsedMs);

        SaveAuditLog(auditScope, "Success", null, contractId, oldStatus, newStatus);
    }

    public void Failed(IDisposable scope, string errorMessage, int? contractId = null, string? oldStatus = null, string? newStatus = null)
    {
        var auditScope = (AuditScope)scope;

        logger.LogWarning(
            "AuditEnd Timestamp={Timestamp:o} Function={FunctionName} Action={Action} User={Username} ContractId={ContractId} OldStatus={OldStatus} NewStatus={NewStatus} RequestBody={RequestBodySummary} Result=Failed ErrorMessage={ErrorMessage} DurationMs={DurationMs}",
            DateTime.Now,
            auditScope.FunctionName,
            auditScope.Action,
            auditScope.Username,
            contractId ?? auditScope.ContractId,
            oldStatus ?? auditScope.OldStatus,
            newStatus ?? auditScope.NewStatus,
            auditScope.RequestBodySummary,
            errorMessage,
            auditScope.ElapsedMs);

        SaveAuditLog(auditScope, "Failed", errorMessage, contractId, oldStatus, newStatus);
    }

    private void SaveAuditLog(
        AuditScope auditScope,
        string result,
        string? errorMessage,
        int? contractId,
        string? oldStatus,
        string? newStatus)
    {
        try
        {
            dbContext.AuditLogs.Add(new AuditLog
            {
                Timestamp = DateTime.Now,
                CorrelationId = Activity.Current?.Id,
                FunctionName = auditScope.FunctionName,
                Action = auditScope.Action,
                Username = auditScope.Username,
                ContractId = contractId ?? auditScope.ContractId,
                OldStatus = oldStatus ?? auditScope.OldStatus,
                NewStatus = newStatus ?? auditScope.NewStatus,
                RequestBodySummary = auditScope.RequestBodySummary,
                Result = result,
                ErrorMessage = errorMessage,
                DurationMs = auditScope.ElapsedMs,
                CreatedAt = DateTime.Now
            });

            dbContext.SaveChanges();
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to persist audit log Function={FunctionName} Action={Action} Result={Result}", auditScope.FunctionName, auditScope.Action, result);
        }
    }

    private sealed class AuditScope(
        string functionName,
        string action,
        string username,
        int? contractId,
        string? oldStatus,
        string? newStatus,
        string? requestBodySummary) : IDisposable
    {
        private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

        public DateTime Timestamp { get; } = DateTime.Now;
        public string FunctionName { get; } = functionName;
        public string Action { get; } = action;
        public string Username { get; } = username;
        public int? ContractId { get; } = contractId;
        public string? OldStatus { get; } = oldStatus;
        public string? NewStatus { get; } = newStatus;
        public string? RequestBodySummary { get; } = requestBodySummary;
        public long ElapsedMs => _stopwatch.ElapsedMilliseconds;

        public void Dispose()
        {
            _stopwatch.Stop();
        }
    }
}
