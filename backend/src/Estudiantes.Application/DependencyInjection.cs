using Estudiantes.Application.Interfaces.Services;
using Estudiantes.Application.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Estudiantes.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(DependencyInjection).Assembly);
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IEstudianteService, EstudianteService>();
        services.AddScoped<ICatalogoService, CatalogoService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}