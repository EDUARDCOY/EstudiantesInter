using Estudiantes.Domain.Entities;

namespace Estudiantes.Application.Interfaces.Repositories;

public interface IUsuarioSistemaRepository
{
    Task<UsuarioSistema?> GetByUserNameOrEmailAsync(string userNameOrEmail, CancellationToken cancellationToken = default);
    Task<UsuarioSistema?> GetByEstudianteIdAsync(int estudianteId, CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsByUserNameAsync(string userName, int? excludeUserId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, int? excludeUserId = null, CancellationToken cancellationToken = default);
    Task AddAsync(UsuarioSistema usuario, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
