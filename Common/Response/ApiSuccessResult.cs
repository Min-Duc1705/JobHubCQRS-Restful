namespace JobHubCQRS.Common.Response;

public class ApiSuccessResult<T> : ApiResponse<T>
{
    public ApiSuccessResult()
        : base(true, 200, "Success") { }

    public ApiSuccessResult(T data)
        : base(true, 200, "Success", data) { }

    public ApiSuccessResult(T data, string message)
        : base(true, 200, message, data) { }
}