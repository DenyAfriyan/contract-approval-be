using ContractApprovalBE.Dtos;
using ContractApprovalBE.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContractApprovalBE.Controllers;

[ApiController]
[Route("api/contracts")]
public class ContractsController(IContractService contractService) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery] ContractQueryParameters queryParameters)
    {
        return Ok(contractService.GetAll(queryParameters, GetUsername()));
    }

    [HttpPost]
    public IActionResult Create(CreateContractRequest request)
    {
        var result = contractService.Create(request, GetUsername());
        if (!result.Succeeded)
        {
            return ToActionResult(result);
        }

        return CreatedAtAction(nameof(GetAll), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPost("{id:int}/submit")]
    public IActionResult Submit(int id)
    {
        return ToActionResult(contractService.Submit(id, GetUsername()));
    }

    [HttpPost("{id:int}/approve")]
    public IActionResult Approve(int id)
    {
        return ToActionResult(contractService.Approve(id, GetUsername()));
    }

    [HttpPost("{id:int}/reject")]
    public IActionResult Reject(int id)
    {
        return ToActionResult(contractService.Reject(id, GetUsername()));
    }

    private IActionResult ToActionResult<T>(ServiceResult<T> result)
    {
        if (result.Succeeded)
        {
            return Ok(result.Value);
        }

        return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
    }

    private string GetUsername()
    {
        return User.Identity?.Name ?? "anonymous";
    }
}
