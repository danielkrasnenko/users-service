using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using UsersService.Infrastructure.AppOptions;
using UsersService.Infrastructure.Services.JwtAuthService;

namespace UsersService.Web.Extensions;

/// <summary>
/// Authentication and Authorization extension methods for <see cref="IServiceCollection"/>
/// </summary>
public static class AuthServiceCollectionExtensions
{
    public static void AddAuth(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtAuthConfig = configuration.GetSection(JwtAuthSettings.JwtAuth).Get<JwtAuthSettings>();

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtAuthConfig.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtAuthConfig.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = JwtAuthService.GetSymmetricSecurityKey(jwtAuthConfig.Secret),
                    ClockSkew = TimeSpan.Zero,
                    NameClaimType = ClaimTypes.NameIdentifier
                };
            });

        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddAuthenticationSchemes(JwtBearerDefaults.AuthenticationScheme)
                .Build();
        });
    }
}