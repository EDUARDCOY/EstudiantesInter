using Estudiantes.Application.Interfaces.Repositories;
using Estudiantes.Domain.Entities;
using Estudiantes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Estudiantes.Infrastructure.Repositories;

public class ProgramaCreditoRepository : IProgramaCreditoRepository
{
    private readonly ApplicationDbContext _context;

    public ProgramaCreditoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProgramaCredito>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ProgramasCredito
            .AsNoTracking()
            .Where(x => x.Activo)
            .OrderBy(x => x.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.ProgramasCredito
            .AnyAsync(x => x.Id == id && x.Activo, cancellationToken);
    }
}