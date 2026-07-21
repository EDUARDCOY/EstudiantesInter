namespace Estudiantes.Application.DTOs.Estudiantes;

public class EstudianteListadoDto
{
    public int Id { get; set; }
    public string Documento { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string ProgramaCredito { get; set; } = string.Empty;
}