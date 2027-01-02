using System;
using System.Collections.Generic;
using System.Text;

// ChoDoCu.Infrastructure/DependencyInjection.cs
using ChoDoCu.Application.Interfaces.Repositories;
using ChoDoCu.Infrastructure.Persistence;
using ChoDoCu.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace ChoDoCu.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(config.GetConnectionString("Default")));

        services.AddScoped<IUserRepository, UserRepository>();

        return services;
    }
}
