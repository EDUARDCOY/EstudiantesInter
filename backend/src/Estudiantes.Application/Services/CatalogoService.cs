using AutoMapper;
using Estudiantes.Application.DTOs.Catalogo;
using Estudiantes.Application.Interfaces.Repositories;
using Estudiantes.Application.Interfaces.Services;

namespace Estudiantes.Application.Services;

public class CatalogoService : ICatalogoService
{
    private readonly IProgramaCreditoRepository _programaCreditoRepository;
    private readonly IProfesorRepository _profesorRepository;
    private readonly IMateriaRepository _materiaRepository;
    private readonly IMapper _mapper;

    public CatalogoService(
        IProgramaCreditoRepository programaCreditoRepository,
        IProfesorRepository profesorRepository,
        IMateriaRepository materiaRepository,
        IMapper mapper)
    {
        _programaCreditoRepository = programaCreditoRepository;
        _profesorRepository = profesorRepository;
        _materiaRepository = materiaRepository;
        _mapper = mapper;
    }

    public async Task<List<ProgramaCreditoDto>> GetProgramasAsync(CancellationToken cancellationToken = default)
    {
        var items = await _programaCreditoRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<ProgramaCreditoDto>>(items);
    }

    public async Task<List<ProfesorDto>> GetProfesoresAsync(CancellationToken cancellationToken = default)
    {
        var items = await _profesorRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<ProfesorDto>>(items);
    }

    public async Task<List<MateriaDto>> GetMateriasAsync(CancellationToken cancellationToken = default)
    {
        var items = await _materiaRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<MateriaDto>>(items);
    }
}