using Estudiantes.Domain.Entities;

namespace Estudiantes.Application.Interfaces.Repositories;

public interface IEstudianteRepository
{
    Task<List<Estudiante>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Estudiante?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByDocumentoAsync(string documento, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default);
    Task AddAsync(Estudiante estudiante, CancellationToken cancellationToken = default);
    void Update(Estudiante estudiante);
    void Delete(Estudiante estudiante);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}