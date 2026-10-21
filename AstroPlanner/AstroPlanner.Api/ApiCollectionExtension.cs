using AstroPlanner.Api.Middleware.Exceptions;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Services;
using AstroPlanner.Infrastructure.Configurations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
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
                services.AddCors(options =>
                {
                    options.AddPolicy("AllowReactApp", policy =>
                    {
                        var allowedOrigins = _configuration.GetSection("AllowedOrigins").Get<string[]>()
                            ?? new[] { "http://localhost:5173" };


                        policy.WithOrigins(allowedOrigins)
                              .AllowAnyMethod()
                              .AllowAnyHeader()
                              .AllowCredentials();
                    });
                });

                services.AddExceptionHandler<GlobalExceptionHandler>();
                services.AddProblemDetails();


                services.AddControllers()
                    .AddJsonOptions(options =>
                    {
                        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
                    });

                services
                    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                    .AddJwtBearer(options =>
                    {
                        options.MapInboundClaims = false;

                        options.TokenValidationParameters = new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,
                            ValidIssuer = _configuration["Jwt:Issuer"],
                            ValidAudience = _configuration["Jwt:Audience"],
                            IssuerSigningKey = new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]!)),
                            ClockSkew = TimeSpan.Zero 
                        };
                    });

                services.AddAuthorization();
                services.Configure<JwtSettings>(_configuration.GetSection("Jwt"));

                return services;
            }
        }
    }
}
