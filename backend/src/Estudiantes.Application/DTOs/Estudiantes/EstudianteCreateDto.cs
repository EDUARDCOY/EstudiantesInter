namespace Estudiantes.Application.DTOs.Estudiantes;

public class EstudianteCreateDto
{
    public string Documento { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly? FechaNacimiento { get; set; }
    public int ProgramaCreditoId { get; set; }
    public List<int> MateriaIds { get; set; } = new();
}