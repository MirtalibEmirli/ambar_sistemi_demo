using Application.Common.Interfaces.Services;
using Infrastructure.Localization;
using Infrastructure.Security.JWT;
using Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

/// <summary>
/// Registers Infrastructure services: configuration options, current-user resolution,
/// JWT issuance, localization, email and file storage.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TokenOptions>(configuration.GetSection("TokenOptions"));
        services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

        services.AddHttpContextAccessor();

        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<IFileService, FileService>();

        // Resources are loaded once from disk.
        services.AddSingleton<ILocalizationService, LocalizationService>();

        return services;
    }
}
