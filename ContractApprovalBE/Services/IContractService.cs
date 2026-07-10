using ContractApprovalBE.Dtos;
using ContractApprovalBE.Models;

namespace ContractApprovalBE.Services;

public interface IContractService
{
    PagedResponse<Contract> GetAll(ContractQueryParameters queryParameters, string username);
    ServiceResult<Contract> Create(CreateContractRequest request, string username);
    ServiceResult<Contract> Submit(int id, string username);
    ServiceResult<Contract> Approve(int id, string username);
    ServiceResult<Contract> Reject(int id, string username);
}
