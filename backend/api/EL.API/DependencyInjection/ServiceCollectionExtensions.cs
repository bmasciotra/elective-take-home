using api.Managers;
using BusinessInterfaces.Data.Cohort;
using BusinessLogic.Context;
using BusinessLogic.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using static api.Libs.Constants;

namespace api.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static void AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        InjectDatabase(services, configuration);
        InjectManagers(services);
        InjectServices(services);
        AddCors(services);
        AddSwagger(services);

        services.AddControllers().AddNewtonsoftJson();
    }

    private static void InjectDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ElectiveContext>(opt =>
        {
            opt.UseNpgsql(configuration.GetConnectionString("DefaultConnection"),
                pg => pg.MigrationsAssembly("EL.API"));
        });
    }

    private static void InjectManagers(this IServiceCollection services)
    {
        services.AddScoped<WaitlistManager>();
        services.AddScoped<CohortManager>();
    }

    private static void InjectServices(this IServiceCollection services)
    {
        services.AddScoped<WaitlistService>();
        services.AddScoped<CohortService>();
    }

    private static void AddSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1",
                new OpenApiInfo { Title = "Elective API", Version = "V1.0.0" });

            // Include XML comments for better documentation
            string xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            string xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

            if (File.Exists(xmlPath))
            {
                c.IncludeXmlComments(xmlPath);
            }

            // Ensure response types are included in the schema
            c.UseAllOfToExtendReferenceSchemas();
            c.SupportNonNullableReferenceTypes();
        });
    }

  

    private static void AddCors(this IServiceCollection services)
    {
        string[] AllowedOrigins = { LocalDevOrigin, DeployedUiOrigin };

        services.AddCors(options =>
        {
            options.AddPolicy(CorsPolicyName, policy =>
            {
                policy.WithOrigins(AllowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            });
        });
    }
}