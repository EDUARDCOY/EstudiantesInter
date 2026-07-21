using Estudiantes.Application.Interfaces.Repositories;
using Estudiantes.Domain.Entities;
using Estudiantes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Estudiantes.Infrastructure.Repositories;

public class ProfesorRepository : IProfesorRepository
{
    private readonly ApplicationDbContext _context;

    public ProfesorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Profesor>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Profesores
            .AsNoTracking()
            .Where(x => x.Activo)
            .OrderBy(x => x.NombreCompleto)
            .ToListAsync(cancellationToken);
    }
}