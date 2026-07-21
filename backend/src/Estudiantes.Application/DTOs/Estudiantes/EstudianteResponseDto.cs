namespace Estudiantes.Application.DTOs.Estudiantes;

public class EstudianteResponseDto
{
    public int Id { get; set; }
    public string Documento { get; set; } = string.Empty;
    public string Nombres { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateOnly? FechaNacimiento { get; set; }
    public int ProgramaCreditoId { get; set; }
    public string ProgramaCredito { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public List<EstudianteMateriaDto> Materias { get; set; } = new();
    public bool UsuarioSistemaCreado { get; set; }
    public string? UsuarioAcceso { get; set; }
    public string? PasswordTemporal { get; set; }
}