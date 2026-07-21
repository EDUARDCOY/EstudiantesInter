using Estudiantes.Domain.Entities;

namespace Estudiantes.Application.Interfaces.Repositories;

public interface IProfesorRepository
{
    Task<List<Profesor>> GetAllAsync(CancellationToken cancellationToken = default);
}