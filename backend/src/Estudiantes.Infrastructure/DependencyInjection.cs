using Estudiantes.Application.Interfaces.Repositories;
using Estudiantes.Application.Interfaces.Security;
using Estudiantes.Infrastructure.Persistence;
using Estudiantes.Infrastructure.Repositories;
using Estudiantes.Infrastructure.Security;
using Estudiantes.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Estudiantes.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' no configurada.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        services.AddScoped<IEstudianteRepository, EstudianteRepository>();
        services.AddScoped<IProgramaCreditoRepository, ProgramaCreditoRepository>();
        services.AddScoped<IMateriaRepository, MateriaRepository>();
        services.AddScoped<IProfesorRepository, ProfesorRepository>();
        services.AddScoped<IUsuarioSistemaRepository, UsuarioSistemaRepository>();
        services.AddScoped<IPasswordHasherService, PasswordHasherService>();
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<AuthSeedService>();

        return services;
    }
}