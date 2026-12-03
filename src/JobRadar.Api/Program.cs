using JobRadar.Api.Services;

// Avoid macOS file-watcher startup hangs; configuration changes require a restart.
Environment.SetEnvironmentVariable("DOTNET_HOSTBUILDER__RELOADCONFIGONCHANGE", "false");
var builder = WebApplication.CreateBuilder(args);
// SerpApi's key is in the request URL; do not log HttpClient URLs.
builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);

builder.Services.AddControllers();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .AllowAnyOrigin()
    .AllowAnyHeader()
    .AllowAnyMethod()));
builder.Services.AddHttpClient<SerpApiGoogleJobsProvider>();
builder.Services.AddSingleton<DemoJobsProvider>();
builder.Services.AddScoped<IJobsProvider>(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var apiKey = Environment.GetEnvironmentVariable("SERPAPI_API_KEY") ?? configuration["SerpApi:ApiKey"];
    return string.IsNullOrWhiteSpace(apiKey)
        ? services.GetRequiredService<DemoJobsProvider>()
        : services.GetRequiredService<SerpApiGoogleJobsProvider>();
});

var app = builder.Build();
app.UseCors();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapControllers();
app.Run();

public partial class Program { }
