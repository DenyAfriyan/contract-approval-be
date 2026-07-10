using System.ComponentModel.DataAnnotations;

namespace ContractApprovalBE.Dtos;

public class CreateContractRequest : IValidatableObject
{
    [Required]
    public string ContractNumber { get; set; } = string.Empty;

    [Required]
    public string CustomerName { get; set; } = string.Empty;

    public decimal ContractValue { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ContractValue <= 0)
        {
            yield return new ValidationResult(
                "ContractValue must be greater than 0.",
                [nameof(ContractValue)]);
        }
    }
}
