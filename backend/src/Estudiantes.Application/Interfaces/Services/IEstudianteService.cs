using Estudiantes.Application.DTOs.Estudiantes;

namespace Estudiantes.Application.Interfaces.Services;

public interface IEstudianteService
{
    Task<List<EstudianteListadoDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<EstudianteResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<EstudianteResponseDto> CreateAsync(EstudianteCreateDto request, CancellationToken cancellationToken = default);
    Task<EstudianteResponseDto> UpdateAsync(int id, EstudianteUpdateDto request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<List<ClassmateBySubjectDto>> GetCompanerosPorMateriaAsync(int estudianteId, CancellationToken cancellationToken = default);
}