using ContractApprovalBE.Dtos;
using ContractApprovalBE.Models;
using ContractApprovalBE.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ContractApprovalBE.Services;

public class ContractService(IContractRepository repository, IAuditLogger auditLogger) : IContractService
{
    public PagedResponse<Contract> GetAll(ContractQueryParameters queryParameters, string username)
    {
        using var audit = auditLogger.BeginScope(
            "GetContracts",
            "LIST_CONTRACTS",
            username,
            requestBodySummary: $"Search={queryParameters.Search}; Page={queryParameters.Page}; PageSize={queryParameters.PageSize}; SortBy={queryParameters.SortBy}; SortDirection={queryParameters.SortDirection}");

        var contracts = repository.GetAll(queryParameters);
        auditLogger.Success(audit, message: $"Count={contracts.Items.Count}; TotalCount={contracts.TotalCount}");

        return contracts;
    }

    public ServiceResult<Contract> Create(CreateContractRequest request, string username)
    {
        using var audit = auditLogger.BeginScope(
            "CreateContract",
            "CREATE_CONTRACT",
            username,
            requestBodySummary: $"ContractNumber={request.ContractNumber}; CustomerName={request.CustomerName}; ContractValue={request.ContractValue}");

        var contractNumber = request.ContractNumber.Trim();
        if (repository.ExistsByContractNumber(contractNumber))
        {
            var errorMessage = $"ContractNumber '{contractNumber}' already exists.";
            auditLogger.Failed(audit, errorMessage);
            return ServiceResult<Contract>.Failure(errorMessage, StatusCodes.Status400BadRequest);
        }

        var contract = new Contract
        {
            ContractNumber = contractNumber,
            CustomerName = request.CustomerName.Trim(),
            ContractValue = request.ContractValue,
            Status = ContractStatuses.Draft,
            CreatedAt = DateTime.Now
        };

        Contract saved;
        try
        {
            saved = repository.Add(contract);
        }
        catch (DbUpdateException)
        {
            var errorMessage = $"ContractNumber '{contractNumber}' already exists.";
            auditLogger.Failed(audit, errorMessage);
            return ServiceResult<Contract>.Failure(errorMessage, StatusCodes.Status400BadRequest);
        }

        auditLogger.Success(audit, saved.Id, newStatus: saved.Status, message: $"ContractNumber={saved.ContractNumber}");

        return ServiceResult<Contract>.Success(saved);
    }

    public ServiceResult<Contract> Submit(int id, string username)
    {
        return ChangeStatus(id, ContractStatuses.Draft, ContractStatuses.Submitted, "SubmitContract", "SUBMIT_CONTRACT", username);
    }

    public ServiceResult<Contract> Approve(int id, string username)
    {
        return ChangeStatus(id, ContractStatuses.Submitted, ContractStatuses.Approved, "ApproveContract", "APPROVE_CONTRACT", username);
    }

    public ServiceResult<Contract> Reject(int id, string username)
    {
        return ChangeStatus(id, ContractStatuses.Submitted, ContractStatuses.Rejected, "RejectContract", "REJECT_CONTRACT", username);
    }

    private ServiceResult<Contract> ChangeStatus(
        int id,
        string requiredStatus,
        string newStatus,
        string functionName,
        string action,
        string username)
    {
        using var audit = auditLogger.BeginScope(functionName, action, username, id, newStatus: newStatus);

        var contract = repository.GetById(id);
        if (contract is null)
        {
            const string errorMessage = "Contract not found.";
            auditLogger.Failed(audit, errorMessage, id);
            return ServiceResult<Contract>.Failure(errorMessage, StatusCodes.Status404NotFound);
        }

        var oldStatus = contract.Status;
        if (contract.Status != requiredStatus)
        {
            var errorMessage = $"Only {requiredStatus} contract can be {newStatus.ToLowerInvariant()}.";
            auditLogger.Failed(audit, errorMessage, id, oldStatus, newStatus);
            return ServiceResult<Contract>.Failure(errorMessage, StatusCodes.Status400BadRequest);
        }

        contract.Status = newStatus;
        repository.Update(contract);

        auditLogger.Success(audit, id, oldStatus, newStatus);
        return ServiceResult<Contract>.Success(contract);
    }
}
