using Estudiantes.Application.Interfaces.Security;
using Estudiantes.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Estudiantes.Infrastructure.Security;

public class PasswordHasherService : IPasswordHasherService
{
    private readonly PasswordHasher<UsuarioSistema> _passwordHasher = new();

    public string HashPassword(UsuarioSistema usuario, string password)
    {
        return _passwordHasher.HashPassword(usuario, password);
    }

    public bool VerifyPassword(UsuarioSistema usuario, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, password);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
