using System.Reflection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using TodoListBackend.Application.Features.Auth.Services;
using TodoListBackend.Application.Mappings;

namespace TodoListBackend.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(Assembly.GetExecutingAssembly());
        services.AddAutoMapper(typeof(MappingProfile));
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}