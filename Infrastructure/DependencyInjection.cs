using Application.Interfaces.Security;
using Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtSection = configuration.GetSection("JwtSettings");
            var jwtKey = jwtSection["Key"];

            if (string.IsNullOrWhiteSpace(jwtKey))
                throw new InvalidOperationException("JwtSettings:Key no está configurada.");

            var jwtExpiry = int.TryParse(jwtSection["ExpiresInMinutes"], out var exp) ? exp : 60;

            services.AddSingleton<IPasswordHasher, PasswordHasher>();
            services.AddSingleton<IJwtGenerator>(sp => new JwtGenerator(jwtKey, jwtExpiry));

            return services;
        }
    }
}
