using System;
using System.Collections.Generic;
using System.Text;

using ChoDoCu.Application.Features.Users.Commands.RegisterUser;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace ChoDoCu.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<RegisterUserHandler>();
        services.AddScoped<IValidator<RegisterUserRequest>, RegisterUserValidator>();

        return services;
    }
}
