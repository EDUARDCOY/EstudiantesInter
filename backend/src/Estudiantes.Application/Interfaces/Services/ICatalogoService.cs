using Estudiantes.Application.DTOs.Catalogo;

namespace Estudiantes.Application.Interfaces.Services;

public interface ICatalogoService
{
    Task<List<ProgramaCreditoDto>> GetProgramasAsync(CancellationToken cancellationToken = default);
    Task<List<ProfesorDto>> GetProfesoresAsync(CancellationToken cancellationToken = default);
    Task<List<MateriaDto>> GetMateriasAsync(CancellationToken cancellationToken = default);
}