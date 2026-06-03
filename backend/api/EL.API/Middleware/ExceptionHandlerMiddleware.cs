using System.Text.Json;
using BusinessInterfaces.Data.Error;
using BusinessInterfaces.Data.Exception;

namespace api.Middleware;

public class ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            await next(httpContext);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An exception occured");

            int statusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                BusinessException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

            httpContext.Response.StatusCode = statusCode;
            httpContext.Response.ContentType = "application/json";

            var response = new WebApiError
            {
                Message = statusCode == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : ex.Message,
                StatusCode = statusCode
            };

            var jsonResponse = JsonSerializer.Serialize(response, JsonOptions);
            await httpContext.Response.WriteAsync(jsonResponse);
        }
    }
}