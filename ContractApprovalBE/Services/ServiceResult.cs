namespace ContractApprovalBE.Services;

public class ServiceResult<T>
{
    private ServiceResult(bool succeeded, T? value, string? errorMessage, int statusCode)
    {
        Succeeded = succeeded;
        Value = value;
        ErrorMessage = errorMessage;
        StatusCode = statusCode;
    }

    public bool Succeeded { get; }
    public T? Value { get; }
    public string? ErrorMessage { get; }
    public int StatusCode { get; }

    public static ServiceResult<T> Success(T value)
    {
        return new ServiceResult<T>(true, value, null, StatusCodes.Status200OK);
    }

    public static ServiceResult<T> Failure(string errorMessage, int statusCode)
    {
        return new ServiceResult<T>(false, default, errorMessage, statusCode);
    }
}
