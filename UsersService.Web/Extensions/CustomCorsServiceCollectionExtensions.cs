using SharedKernel.Utils.Constants;

namespace UsersService.Web.Extensions;

/// <summary>
/// Custom CORS extension methods for <see cref="IServiceCollection"/>
/// </summary>
public static class CustomCorsServiceCollectionExtensions
{
    public const string CorsPolicyName = "EnableCORS";
    
    public static void AddCustomCors(this IServiceCollection services, IWebHostEnvironment environment)
    {
        services.AddCors(opt =>
        {
            opt.AddPolicy(CorsPolicyName, builder =>
            {
                // TODO: set domain from env or config (deployment-level settings)
                builder.WithOrigins(environment.IsDevelopment()
                    ? "http://localhost:5000"
                    : OriginConstants.MainDomain);

                builder
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials()
                    .WithExposedHeaders("Content-Disposition");
            });
        });
    }
}