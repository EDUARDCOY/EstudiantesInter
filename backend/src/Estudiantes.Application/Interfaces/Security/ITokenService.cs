using Estudiantes.Domain.Entities;

namespace Estudiantes.Application.Interfaces.Security;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateToken(UsuarioSistema usuario);
}
