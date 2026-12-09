using AstroPlanner.Application.Interfaces.Repositories;
using AstroPlanner.Application.Interfaces.Security;
using AstroPlanner.Application.Interfaces.Services;
using AstroPlanner.Application.Services;
using AstroPlanner.Infrastructure.Configurations;
using AstroPlanner.Infrastructure.Configurations.Settings;
using AstroPlanner.Infrastructure.Repositories;
using AstroPlanner.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AstroPlanner.Infrastructure
{
    public static class InfrastructureCollectionExtension
    {        
        extension(IServiceCollection services)
        {
            public IServiceCollection AddInfrastructure(IConfiguration _configuration)
            {
                services.AddOptions<ConnectionStrings>()
                    .Bind(_configuration.GetSection(ConnectionStrings.SectionName))
                    .ValidateDataAnnotations()
                    .ValidateOnStart();

                services.AddDbContext<AstroPlannerDbContext>((serviceProvider, options) =>
                {
                    var dbSettings = serviceProvider.GetRequiredService<IOptions<ConnectionStrings>>().Value;
                    options.UseSqlServer(dbSettings.AstroPlannerDb, sql => sql.EnableRetryOnFailure());
                });


                services.AddScoped<IEventRepository, EventRepository>();
                services.AddScoped<ISpaceObjectRepository, SpaceObjectRepository>();
                services.AddScoped<IPasswordHasher, PasswordHasher>();
                services.AddScoped<IUserRepository, UserRepository>();
                services.AddScoped<ITokenService, TokenService>();
                services.AddScoped<ITokenRepository, TokenRepository>();
                return services; 
            }
        }
    }
}
