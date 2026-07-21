namespace Estudiantes.Application.DTOs.Estudiantes;

public class EstudianteMateriaDto
{
    public int MateriaId { get; set; }
    public string MateriaNombre { get; set; } = string.Empty;
    public string MateriaCodigo { get; set; } = string.Empty;
    public int Creditos { get; set; }
    public int ProfesorId { get; set; }
    public string ProfesorNombre { get; set; } = string.Empty;
}