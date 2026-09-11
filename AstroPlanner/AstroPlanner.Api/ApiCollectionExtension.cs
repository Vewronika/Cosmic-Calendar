using AstroPlanner.Api.Middleware.Exceptions;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace AstroPlanner.Api
{
    public static class ApiCollectionExtension
    {
        extension(IServiceCollection services)
        {
            public IServiceCollection AddApi()
            {
                services.AddCors(options =>
                {
                    options.AddPolicy("AllowReactApp", policy =>
                    {
                        policy.WithOrigins("http://localhost:5173")
                              .AllowAnyMethod()
                              .AllowAnyHeader();
                    });
                });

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
