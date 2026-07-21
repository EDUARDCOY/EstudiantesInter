using Estudiantes.Application.Interfaces.Repositories;
using Estudiantes.Domain.Entities;
using Estudiantes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Estudiantes.Infrastructure.Repositories;

public class EstudianteRepository : IEstudianteRepository
{
    private readonly ApplicationDbContext _context;

    public EstudianteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Estudiante>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Estudiantes
            .AsNoTracking()
            .Include(x => x.ProgramaCredito)
            .Include(x => x.EstudianteMaterias)
                .ThenInclude(x => x.Materia)
                    .ThenInclude(x => x!.Profesor)
            .OrderBy(x => x.Nombres)
            .ThenBy(x => x.Apellidos)
            .ToListAsync(cancellationToken);
    }

    public async Task<Estudiante?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Estudiantes
            .Include(x => x.ProgramaCredito)
            .Include(x => x.EstudianteMaterias)
                .ThenInclude(x => x.Materia)
                    .ThenInclude(x => x!.Profesor)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByDocumentoAsync(string documento, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        return await _context.Estudiantes
            .AnyAsync(x => x.Documento == documento && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        return await _context.Estudiantes
            .AnyAsync(x => x.Email == email && (!excludeId.HasValue || x.Id != excludeId.Value), cancellationToken);
    }

    public async Task AddAsync(Estudiante estudiante, CancellationToken cancellationToken = default)
    {
        await _context.Estudiantes.AddAsync(estudiante, cancellationToken);
    }

    public void Update(Estudiante estudiante)
    {
        _context.Estudiantes.Update(estudiante);
    }

    public void Delete(Estudiante estudiante)
    {
        _context.Estudiantes.Remove(estudiante);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}