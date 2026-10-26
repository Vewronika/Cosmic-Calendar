using AstroPlanner.Api.Configurations;
using AstroPlanner.Api.Middleware.Exceptions;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Services;
using AstroPlanner.Infrastructure.Configurations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Api
{
    public static class ApiCollectionExtension
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddApi(IConfiguration _configuration)
            {
                services.AddOptions<CorsSettings>()
                    .Bind(_configuration.GetSection(CorsSettings.SectionName))
                    .ValidateDataAnnotations()
                    .ValidateOnStart();

                services.AddOptions<JwtSettings>()
                    .Bind(_configuration.GetSection(JwtSettings.SectionName))
                    .ValidateDataAnnotations()
                    .ValidateOnStart();


                services.AddOptions<Microsoft.AspNetCore.Cors.Infrastructure.CorsOptions>()
                 .Configure<IOptions<CorsSettings>>((options, corsOptions) =>
                 {
                     var settings = corsOptions.Value;

                     options.AddPolicy(CorsSettings.PolicyName, policy =>
                     {
                         policy.WithOrigins(settings.AllowedOrigins)
                               .AllowAnyMethod()
                               .AllowAnyHeader()
                               .AllowCredentials();
                     });
                 });


                services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                    .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
                    {
                        var settings = jwtOptions.Value;

                        options.MapInboundClaims = false;
                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,
                            ValidIssuer = settings.Issuer,
                            ValidAudience = settings.Audience,
                            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey)),
                            ClockSkew = TimeSpan.Zero
                        };
                    });

                services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
                services.AddAuthorization();

                services.AddExceptionHandler<GlobalExceptionHandler>();
                services.AddProblemDetails();
                services.AddControllers()
                    .AddJsonOptions(options =>
                    {
                        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
                    });

                return services;
            }
        }
    }
}
