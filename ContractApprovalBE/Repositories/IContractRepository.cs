using ContractApprovalBE.Models;
using ContractApprovalBE.Dtos;

namespace ContractApprovalBE.Repositories;

public interface IContractRepository
{
    PagedResponse<Contract> GetAll(ContractQueryParameters queryParameters);
    Contract? GetById(int id);
    bool ExistsByContractNumber(string contractNumber);
    Contract Add(Contract contract);
    void Update(Contract contract);
}
