using api.Middleware;
using static api.Libs.Constants;

namespace api.RequestPipeline;

public static class WebApplicationExtensions
{
    public static void InitializeApplication(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseRouting();
        app.UseCors(CorsPolicyName);

        app.UseAuthentication();
        app.UseMiddleware<ExceptionHandlerMiddleware>();

        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}