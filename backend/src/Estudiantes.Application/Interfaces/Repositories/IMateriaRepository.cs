using Estudiantes.Domain.Entities;

namespace Estudiantes.Application.Interfaces.Repositories;

public interface IMateriaRepository
{
    Task<List<Materia>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<Materia>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default);
}