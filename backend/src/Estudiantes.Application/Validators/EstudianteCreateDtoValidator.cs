using Estudiantes.Application.DTOs.Estudiantes;
using FluentValidation;

namespace Estudiantes.Application.Validators;

public class EstudianteCreateDtoValidator : AbstractValidator<EstudianteCreateDto>
{
    public EstudianteCreateDtoValidator()
    {
        RuleFor(x => x.Documento)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.Nombres)
            .NotEmpty()
            .MaximumLength(120);

        RuleFor(x => x.Apellidos)
            .NotEmpty()
            .MaximumLength(120);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(150);

        RuleFor(x => x.ProgramaCreditoId)
            .GreaterThan(0);

        RuleFor(x => x.MateriaIds)
            .NotNull()
            .Must(x => x.Count is > 0 and <= 3)
            .WithMessage("El estudiante debe seleccionar entre 1 y 3 materias.")
            .Must(x => x.Distinct().Count() == x.Count)
            .WithMessage("No se permiten materias repetidas.");
    }
}