using ContractApprovalBE.Data;
using ContractApprovalBE.Dtos;
using ContractApprovalBE.Models;
using Microsoft.EntityFrameworkCore;

namespace ContractApprovalBE.Repositories;

public class SqlServerContractRepository(ApplicationDbContext dbContext) : IContractRepository
{
    public PagedResponse<Contract> GetAll(ContractQueryParameters queryParameters)
    {
        var query = dbContext.Contracts.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(queryParameters.Search))
        {
            var search = queryParameters.Search.Trim();
            query = query.Where(contract =>
                contract.ContractNumber.Contains(search) ||
                contract.CustomerName.Contains(search) ||
                contract.Status.Contains(search));
        }

        var totalCount = query.Count();
        var sortDirection = NormalizeSortDirection(queryParameters.SortDirection);
        var sortBy = NormalizeSortBy(queryParameters.SortBy);

        query = ApplySort(query, sortBy, sortDirection);

        var items = query
            .Skip((queryParameters.Page - 1) * queryParameters.PageSize)
            .Take(queryParameters.PageSize)
            .ToList();

        return new PagedResponse<Contract>
        {
            Items = items,
            Page = queryParameters.Page,
            PageSize = queryParameters.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)queryParameters.PageSize),
            Search = queryParameters.Search,
            SortBy = sortBy,
            SortDirection = sortDirection
        };
    }

    public Contract? GetById(int id)
    {
        return dbContext.Contracts.FirstOrDefault(contract => contract.Id == id);
    }

    public bool ExistsByContractNumber(string contractNumber)
    {
        var normalizedContractNumber = contractNumber.Trim();
        return dbContext.Contracts.Any(contract => contract.ContractNumber == normalizedContractNumber);
    }

    public Contract Add(Contract contract)
    {
        dbContext.Contracts.Add(contract);
        dbContext.SaveChanges();
        return contract;
    }

    public void Update(Contract contract)
    {
        dbContext.Contracts.Update(contract);
        dbContext.SaveChanges();
    }

    private static string NormalizeSortBy(string? sortBy)
    {
        return sortBy?.Trim().ToLowerInvariant() switch
        {
            "id" => "id",
            "contractnumber" => "contractNumber",
            "customername" => "customerName",
            "contractvalue" => "contractValue",
            "status" => "status",
            "createdat" => "createdAt",
            _ => "createdAt"
        };
    }

    private static string NormalizeSortDirection(string? sortDirection)
    {
        return string.Equals(sortDirection, "asc", StringComparison.OrdinalIgnoreCase) ? "asc" : "desc";
    }

    private static IQueryable<Contract> ApplySort(IQueryable<Contract> query, string sortBy, string sortDirection)
    {
        var descending = sortDirection == "desc";

        return sortBy switch
        {
            "id" => descending
                ? query.OrderByDescending(contract => contract.Id)
                : query.OrderBy(contract => contract.Id),
            "contractNumber" => descending
                ? query.OrderByDescending(contract => contract.ContractNumber).ThenByDescending(contract => contract.Id)
                : query.OrderBy(contract => contract.ContractNumber).ThenBy(contract => contract.Id),
            "customerName" => descending
                ? query.OrderByDescending(contract => contract.CustomerName).ThenByDescending(contract => contract.Id)
                : query.OrderBy(contract => contract.CustomerName).ThenBy(contract => contract.Id),
            "contractValue" => descending
                ? query.OrderByDescending(contract => contract.ContractValue).ThenByDescending(contract => contract.Id)
                : query.OrderBy(contract => contract.ContractValue).ThenBy(contract => contract.Id),
            "status" => descending
                ? query.OrderByDescending(contract => contract.Status).ThenByDescending(contract => contract.Id)
                : query.OrderBy(contract => contract.Status).ThenBy(contract => contract.Id),
            _ => descending
                ? query.OrderByDescending(contract => contract.CreatedAt).ThenByDescending(contract => contract.Id)
                : query.OrderBy(contract => contract.CreatedAt).ThenBy(contract => contract.Id)
        };
    }
}
