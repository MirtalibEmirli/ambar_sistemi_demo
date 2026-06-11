namespace NextWareHouse.Api.Extensions;

/// <summary>
/// Basic permissive CORS policy for the API.
/// </summary>
public static class CorsExtensions
{
    public const string PolicyName = "AppCorsPolicy";

    public static IServiceCollection AddAppCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod());
        });

        return services;
    }
}
