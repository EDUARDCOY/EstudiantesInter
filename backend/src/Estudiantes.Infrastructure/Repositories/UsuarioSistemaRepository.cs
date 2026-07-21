using Estudiantes.Application.Interfaces.Repositories;
using Estudiantes.Domain.Entities;
using Estudiantes.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Estudiantes.Infrastructure.Repositories;

public class UsuarioSistemaRepository : IUsuarioSistemaRepository
{
    private readonly ApplicationDbContext _context;

    public UsuarioSistemaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UsuarioSistema?> GetByUserNameOrEmailAsync(string userNameOrEmail, CancellationToken cancellationToken = default)
    {
        var normalized = userNameOrEmail.Trim().ToLowerInvariant();

        return await _context.UsuariosSistema
            .FirstOrDefaultAsync(
                x => x.Activo &&
                     (x.UserName.ToLower() == normalized || x.Email.ToLower() == normalized),
                cancellationToken);
    }

    public async Task<UsuarioSistema?> GetByEstudianteIdAsync(int estudianteId, CancellationToken cancellationToken = default)
    {
        return await _context.UsuariosSistema
            .FirstOrDefaultAsync(x => x.EstudianteId == estudianteId, cancellationToken);
    }

    public Task<bool> AnyAsync(CancellationToken cancellationToken = default)
    {
        return _context.UsuariosSistema.AnyAsync(cancellationToken);
    }

    public Task<bool> ExistsByUserNameAsync(string userName, int? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        var normalized = userName.Trim().ToLowerInvariant();
        return _context.UsuariosSistema.AnyAsync(
            x => x.UserName.ToLower() == normalized && (!excludeUserId.HasValue || x.Id != excludeUserId.Value),
            cancellationToken);
    }

    public Task<bool> ExistsByEmailAsync(string email, int? excludeUserId = null, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return _context.UsuariosSistema.AnyAsync(
            x => x.Email.ToLower() == normalized && (!excludeUserId.HasValue || x.Id != excludeUserId.Value),
            cancellationToken);
    }

    public async Task AddAsync(UsuarioSistema usuario, CancellationToken cancellationToken = default)
    {
        await _context.UsuariosSistema.AddAsync(usuario, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
