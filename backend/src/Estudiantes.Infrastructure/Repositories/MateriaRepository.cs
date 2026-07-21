using Estudiantes.Application.Interfaces.Repositories;
using Estudiantes.Domain.Entities;
using Estudiantes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Estudiantes.Infrastructure.Repositories;

public class MateriaRepository : IMateriaRepository
{
    private readonly ApplicationDbContext _context;

    public MateriaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Materia>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Materias
            .AsNoTracking()
            .Include(x => x.Profesor)
            .Where(x => x.Activo)
            .OrderBy(x => x.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Materia>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
    {
        var idSet = ids.Distinct().ToList();
        return await _context.Materias
            .AsNoTracking()
            .Include(x => x.Profesor)
            .Where(x => x.Activo && idSet.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }
}