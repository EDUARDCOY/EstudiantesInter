using Estudiantes.Domain.Entities;

namespace Estudiantes.Application.Interfaces.Security;

public interface IPasswordHasherService
{
    string HashPassword(UsuarioSistema usuario, string password);
    bool VerifyPassword(UsuarioSistema usuario, string password);
}
