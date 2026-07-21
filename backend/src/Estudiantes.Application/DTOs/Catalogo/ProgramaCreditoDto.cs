namespace Estudiantes.Application.DTOs.Catalogo;

public class ProgramaCreditoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int CreditosRequeridos { get; set; }
}