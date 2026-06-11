using System.Globalization;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Application;
using Infrastructure;
using Infrastructure.Security.JWT.Configuration;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.RateLimiting;
using NextWareHouse.Api.Extensions;
using Persistance;
using Persistance.Context;

var builder = WebApplication.CreateBuilder(args);

// ---- Services ------------------------------------------------------------
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddPersistance(builder.Configuration);

builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddAuthorization();

builder.Services.AddAppCors();
builder.Services.AddCustomSwagger();

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromSeconds(10)
            }));
});

var supportedCultures = new[] { new CultureInfo("az"), new CultureInfo("en"), new CultureInfo("ru") };

var app = builder.Build();

// ---- Database initialization (active context only) -----------------------
await InitializeDatabaseAsync(app);

// ---- Middleware pipeline -------------------------------------------------
app.UseCustomExceptionHandler();

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("az"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});

app.UseCustomSwaggerUI();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors(CorsExtensions.PolicyName);

app.UseAuthentication();
app.UseAuthorization();

app.UseRateLimiter();

app.MapControllers();

app.Run();

// ---- Local functions -----------------------------------------------------
static async Task InitializeDatabaseAsync(WebApplication app)
{
    var configuration = app.Configuration;
    var migrateOnStartup = !bool.TryParse(configuration["DatabaseSettings:MigrateOnStartup"], out var migrate) || migrate;
    if (!migrateOnStartup)
        return;

    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var useDevDb = bool.TryParse(configuration["DatabaseSettings:UseDevDbAsDefault"], out var devFlag) && devFlag;
        if (useDevDb)
            await services.GetRequiredService<DevDbInitializer>().InitializeAsync();
        else
            await services.GetRequiredService<ProdDbContextInitializer>().InitializeAsync();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database initialization failed at startup. The API will still start.");
    }
}

// Exposed for integration testing.
public partial class Program;
