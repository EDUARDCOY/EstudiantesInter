using AutoMapper;
using Estudiantes.Application.DTOs.Catalogo;
using Estudiantes.Application.DTOs.Estudiantes;
using Estudiantes.Domain.Entities;

namespace Estudiantes.Application.Mappings;

public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<ProgramaCredito, ProgramaCreditoDto>();
        CreateMap<Profesor, ProfesorDto>();

        CreateMap<Materia, MateriaDto>()
            .ForMember(dest => dest.ProfesorNombre, opt => opt.MapFrom(src => src.Profesor != null ? src.Profesor.NombreCompleto : string.Empty));

        CreateMap<EstudianteMateria, EstudianteMateriaDto>()
            .ForMember(dest => dest.MateriaId, opt => opt.MapFrom(src => src.MateriaId))
            .ForMember(dest => dest.MateriaNombre, opt => opt.MapFrom(src => src.Materia != null ? src.Materia.Nombre : string.Empty))
            .ForMember(dest => dest.MateriaCodigo, opt => opt.MapFrom(src => src.Materia != null ? src.Materia.Codigo : string.Empty))
            .ForMember(dest => dest.Creditos, opt => opt.MapFrom(src => src.Materia != null ? src.Materia.Creditos : 0))
            .ForMember(dest => dest.ProfesorId, opt => opt.MapFrom(src => src.Materia != null ? src.Materia.ProfesorId : 0))
            .ForMember(dest => dest.ProfesorNombre, opt => opt.MapFrom(src => src.Materia != null && src.Materia.Profesor != null ? src.Materia.Profesor.NombreCompleto : string.Empty));

        CreateMap<Estudiante, EstudianteListadoDto>()
            .ForMember(dest => dest.NombreCompleto, opt => opt.MapFrom(src => $"{src.Nombres} {src.Apellidos}".Trim()))
            .ForMember(dest => dest.ProgramaCredito, opt => opt.MapFrom(src => src.ProgramaCredito != null ? src.ProgramaCredito.Nombre : string.Empty));

        CreateMap<Estudiante, EstudianteResponseDto>()
            .ForMember(dest => dest.ProgramaCredito, opt => opt.MapFrom(src => src.ProgramaCredito != null ? src.ProgramaCredito.Nombre : string.Empty))
            .ForMember(dest => dest.Materias, opt => opt.MapFrom(src => src.EstudianteMaterias));
    }
}