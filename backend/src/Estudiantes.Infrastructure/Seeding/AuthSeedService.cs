using Estudiantes.Application.Interfaces.Repositories;
using Estudiantes.Application.Interfaces.Security;
using Estudiantes.Domain.Entities;
using Estudiantes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Estudiantes.Infrastructure.Seeding;

public class AuthSeedService
{
    private readonly IUsuarioSistemaRepository _usuarioSistemaRepository;
    private readonly IPasswordHasherService _passwordHasherService;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;

    public AuthSeedService(
        IUsuarioSistemaRepository usuarioSistemaRepository,
        IPasswordHasherService passwordHasherService,
        IConfiguration configuration,
        ApplicationDbContext context)
    {
        _usuarioSistemaRepository = usuarioSistemaRepository;
        _passwordHasherService = passwordHasherService;
        _configuration = configuration;
        _context = context;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await EnsureAuthTableAsync(cancellationToken);

        if (await _usuarioSistemaRepository.AnyAsync(cancellationToken))
        {
            return;
        }

        var userName = _configuration["SeedUser:UserName"] ?? "admin";
        var email = _configuration["SeedUser:Email"] ?? "admin@estudiantes.local";
        var fullName = _configuration["SeedUser:FullName"] ?? "Administrador General";
        var role = _configuration["SeedUser:Role"] ?? "Admin";
        var password = _configuration["SeedUser:Password"] ?? "Admin123*";

        var user = new UsuarioSistema
        {
            UserName = userName,
            Email = email,
            NombreCompleto = fullName,
            Rol = role,
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasherService.HashPassword(user, password);

        await _usuarioSistemaRepository.AddAsync(user, cancellationToken);
        await _usuarioSistemaRepository.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureAuthTableAsync(CancellationToken cancellationToken)
    {
        const string sql = @"
CREATE TABLE IF NOT EXISTS usuarios_sistema (
  id INT NOT NULL AUTO_INCREMENT,
    estudiante_id INT NULL,
  username VARCHAR(60) NOT NULL,
  nombre_completo VARCHAR(150) NOT NULL,
  email VARCHAR(150) NOT NULL,
  password_hash VARCHAR(500) NOT NULL,
  rol VARCHAR(50) NOT NULL DEFAULT 'Admin',
  activo TINYINT(1) NOT NULL DEFAULT 1,
  fecha_creacion DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (id),
    UNIQUE KEY uq_usuarios_sistema_estudiante_id (estudiante_id),
  UNIQUE KEY uq_usuarios_sistema_username (username),
    UNIQUE KEY uq_usuarios_sistema_email (email)
);";

        await _context.Database.ExecuteSqlRawAsync(sql, cancellationToken);

                const string alterSql = @"
            ALTER TABLE usuarios_sistema
              ADD COLUMN IF NOT EXISTS estudiante_id INT NULL;";

                await _context.Database.ExecuteSqlRawAsync(alterSql, cancellationToken);
    }
}
