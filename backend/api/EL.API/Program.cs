using api.DependencyInjection;
using api.RequestPipeline;

IConfigurationRoot configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables().Build();

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddConfiguration(configuration);

builder.Services.AddServices(builder.Configuration);

WebApplication app = builder.Build();

app.InitializeApplication();