using AutoMapper;
using Estudiantes.Application.Common.Exceptions;
using Estudiantes.Application.DTOs.Estudiantes;
using Estudiantes.Application.Interfaces.Repositories;
using Estudiantes.Application.Interfaces.Security;
using Estudiantes.Application.Interfaces.Services;
using Estudiantes.Domain.Entities;
using Microsoft.Extensions.Configuration;

namespace Estudiantes.Application.Services;

public class EstudianteService : IEstudianteService
{
    private readonly IEstudianteRepository _estudianteRepository;
    private readonly IProgramaCreditoRepository _programaCreditoRepository;
    private readonly IMateriaRepository _materiaRepository;
    private readonly IUsuarioSistemaRepository _usuarioSistemaRepository;
    private readonly IPasswordHasherService _passwordHasherService;
    private readonly IConfiguration _configuration;
    private readonly IMapper _mapper;

    public EstudianteService(
        IEstudianteRepository estudianteRepository,
        IProgramaCreditoRepository programaCreditoRepository,
        IMateriaRepository materiaRepository,
        IUsuarioSistemaRepository usuarioSistemaRepository,
        IPasswordHasherService passwordHasherService,
        IConfiguration configuration,
        IMapper mapper)
    {
        _estudianteRepository = estudianteRepository;
        _programaCreditoRepository = programaCreditoRepository;
        _materiaRepository = materiaRepository;
        _usuarioSistemaRepository = usuarioSistemaRepository;
        _passwordHasherService = passwordHasherService;
        _configuration = configuration;
        _mapper = mapper;
    }

    public async Task<List<EstudianteListadoDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _estudianteRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<List<EstudianteListadoDto>>(entities);
    }

    public async Task<EstudianteResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _estudianteRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Estudiante no encontrado.");

        return _mapper.Map<EstudianteResponseDto>(entity);
    }

    public async Task<EstudianteResponseDto> CreateAsync(EstudianteCreateDto request, CancellationToken cancellationToken = default)
    {
        await ValidateBusinessRulesAsync(request.Documento, request.Email, request.ProgramaCreditoId, request.MateriaIds, null, cancellationToken);

        var userName = request.Documento.Trim();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _usuarioSistemaRepository.ExistsByUserNameAsync(userName, null, cancellationToken))
        {
            throw new AppException("Ya existe un usuario del sistema con el mismo documento.");
        }

        if (await _usuarioSistemaRepository.ExistsByEmailAsync(email, null, cancellationToken))
        {
            throw new AppException("Ya existe un usuario del sistema con el mismo correo electrónico.");
        }

        var entity = new Estudiante
        {
            Documento = userName,
            Nombres = request.Nombres.Trim(),
            Apellidos = request.Apellidos.Trim(),
            Email = email,
            FechaNacimiento = request.FechaNacimiento,
            ProgramaCreditoId = request.ProgramaCreditoId,
            FechaRegistro = DateTime.UtcNow,
            EstudianteMaterias = request.MateriaIds
                .Distinct()
                .Select(id => new EstudianteMateria
                {
                    MateriaId = id,
                    FechaInscripcion = DateTime.UtcNow
                })
                .ToList()
        };

        await _estudianteRepository.AddAsync(entity, cancellationToken);
        await _estudianteRepository.SaveChangesAsync(cancellationToken);

        var defaultStudentPassword = _configuration["StudentUser:DefaultPassword"] ?? "Estudiante123*";
        var createdUser = new UsuarioSistema
        {
            EstudianteId = entity.Id,
            UserName = entity.Documento,
            NombreCompleto = $"{entity.Nombres} {entity.Apellidos}".Trim(),
            Email = entity.Email,
            Rol = "Estudiante",
            Activo = true,
            FechaCreacion = DateTime.UtcNow
        };
        createdUser.PasswordHash = _passwordHasherService.HashPassword(createdUser, defaultStudentPassword);

        await _usuarioSistemaRepository.AddAsync(createdUser, cancellationToken);
        await _usuarioSistemaRepository.SaveChangesAsync(cancellationToken);

        var created = await _estudianteRepository.GetByIdAsync(entity.Id, cancellationToken)
            ?? throw new AppException("No fue posible consultar el estudiante creado.", 500);

        var response = _mapper.Map<EstudianteResponseDto>(created);
        response.UsuarioSistemaCreado = true;
        response.UsuarioAcceso = createdUser.UserName;
        response.PasswordTemporal = defaultStudentPassword;

        return response;
    }

    public async Task<EstudianteResponseDto> UpdateAsync(int id, EstudianteUpdateDto request, CancellationToken cancellationToken = default)
    {
        var entity = await _estudianteRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Estudiante no encontrado.");

        await ValidateBusinessRulesAsync(request.Documento, request.Email, request.ProgramaCreditoId, request.MateriaIds, id, cancellationToken);

        entity.Documento = request.Documento.Trim();
        entity.Nombres = request.Nombres.Trim();
        entity.Apellidos = request.Apellidos.Trim();
        entity.Email = request.Email.Trim().ToLowerInvariant();
        entity.FechaNacimiento = request.FechaNacimiento;
        entity.ProgramaCreditoId = request.ProgramaCreditoId;

        var linkedUser = await _usuarioSistemaRepository.GetByEstudianteIdAsync(entity.Id, cancellationToken);
        if (linkedUser is not null)
        {
            var desiredUserName = entity.Documento;
            var desiredEmail = entity.Email;

            if (await _usuarioSistemaRepository.ExistsByUserNameAsync(desiredUserName, linkedUser.Id, cancellationToken))
            {
                throw new AppException("El documento no se puede actualizar porque ya existe en otro usuario del sistema.");
            }

            if (await _usuarioSistemaRepository.ExistsByEmailAsync(desiredEmail, linkedUser.Id, cancellationToken))
            {
                throw new AppException("El correo no se puede actualizar porque ya existe en otro usuario del sistema.");
            }

            linkedUser.UserName = desiredUserName;
            linkedUser.Email = desiredEmail;
            linkedUser.NombreCompleto = $"{entity.Nombres} {entity.Apellidos}".Trim();
        }

        entity.EstudianteMaterias.Clear();
        foreach (var materiaId in request.MateriaIds.Distinct())
        {
            entity.EstudianteMaterias.Add(new EstudianteMateria
            {
                EstudianteId = entity.Id,
                MateriaId = materiaId,
                FechaInscripcion = DateTime.UtcNow
            });
        }

        _estudianteRepository.Update(entity);
        await _estudianteRepository.SaveChangesAsync(cancellationToken);
        await _usuarioSistemaRepository.SaveChangesAsync(cancellationToken);

        var updated = await _estudianteRepository.GetByIdAsync(entity.Id, cancellationToken)
            ?? throw new AppException("No fue posible consultar el estudiante actualizado.", 500);

        return _mapper.Map<EstudianteResponseDto>(updated);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _estudianteRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Estudiante no encontrado.");

        _estudianteRepository.Delete(entity);
        await _estudianteRepository.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<ClassmateBySubjectDto>> GetCompanerosPorMateriaAsync(int estudianteId, CancellationToken cancellationToken = default)
    {
        var entity = await _estudianteRepository.GetByIdAsync(estudianteId, cancellationToken)
            ?? throw new NotFoundException("Estudiante no encontrado.");

        var ownSubjectIds = entity.EstudianteMaterias.Select(x => x.MateriaId).ToHashSet();
        var allStudents = await _estudianteRepository.GetAllAsync(cancellationToken);

        var classmatesBySubject = entity.EstudianteMaterias
            .Select(sm =>
            {
                var classmates = allStudents
                    .Where(s => s.Id != estudianteId)
                    .Where(s => s.EstudianteMaterias.Any(m => m.MateriaId == sm.MateriaId))
                    .Select(s => $"{s.Nombres} {s.Apellidos}".Trim())
                    .Distinct()
                    .OrderBy(n => n)
                    .ToList();

                return new ClassmateBySubjectDto
                {
                    MateriaId = sm.MateriaId,
                    MateriaNombre = sm.Materia?.Nombre ?? string.Empty,
                    Companeros = classmates
                };
            })
            .OrderBy(x => x.MateriaNombre)
            .ToList();

        return classmatesBySubject;
    }

    private async Task ValidateBusinessRulesAsync(
        string documento,
        string email,
        int programaCreditoId,
        List<int> materiaIds,
        int? estudianteId,
        CancellationToken cancellationToken)
    {
        if (materiaIds.Count is 0 or > 3)
        {
            throw new AppException("El estudiante debe seleccionar entre 1 y 3 materias.");
        }

        if (materiaIds.Distinct().Count() != materiaIds.Count)
        {
            throw new AppException("No se permiten materias repetidas.");
        }

        if (!await _programaCreditoRepository.ExistsAsync(programaCreditoId, cancellationToken))
        {
            throw new AppException("El programa de crédito seleccionado no existe.");
        }

        if (await _estudianteRepository.ExistsByDocumentoAsync(documento.Trim(), estudianteId, cancellationToken))
        {
            throw new AppException("Ya existe un estudiante con el mismo documento.");
        }

        if (await _estudianteRepository.ExistsByEmailAsync(email.Trim().ToLowerInvariant(), estudianteId, cancellationToken))
        {
            throw new AppException("Ya existe un estudiante con el mismo correo electrónico.");
        }

        var materias = await _materiaRepository.GetByIdsAsync(materiaIds, cancellationToken);
        if (materias.Count != materiaIds.Distinct().Count())
        {
            throw new AppException("Una o más materias seleccionadas no existen.");
        }

        var profesoresDuplicados = materias
            .GroupBy(m => m.ProfesorId)
            .Where(g => g.Count() > 1)
            .ToList();

        if (profesoresDuplicados.Count > 0)
        {
            throw new AppException("No se permite inscribir dos materias con el mismo profesor.");
        }
    }
}