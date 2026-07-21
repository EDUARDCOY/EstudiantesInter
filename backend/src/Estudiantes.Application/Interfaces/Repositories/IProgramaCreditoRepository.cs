using Estudiantes.Domain.Entities;

namespace Estudiantes.Application.Interfaces.Repositories;

public interface IProgramaCreditoRepository
{
    Task<List<ProgramaCredito>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
}