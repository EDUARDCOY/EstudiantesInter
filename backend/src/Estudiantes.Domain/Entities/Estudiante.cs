namespace Estudiantes.Domain.Entities;

public class Estudiante
{
    public int Id { get; set; }
    public string Documento { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly? FechaNacimiento { get; set; }
    public int ProgramaCreditoId { get; set; }
    public DateTime FechaRegistro { get; set; }
    public bool Activo { get; set; } = true;

    public ProgramaCredito? ProgramaCredito { get; set; }
    public ICollection<EstudianteMateria> EstudianteMaterias { get; set; } = new List<EstudianteMateria>();
}