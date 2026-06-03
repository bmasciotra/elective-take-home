namespace BusinessInterfaces.Data.Error;

public class WebApiError
{
    public required string Message { get; init; }
    public required int StatusCode { get; init; }
}