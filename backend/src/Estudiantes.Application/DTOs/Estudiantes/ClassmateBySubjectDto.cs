namespace Estudiantes.Application.DTOs.Estudiantes;

public class ClassmateBySubjectDto
{
    public int MateriaId { get; set; }
    public string MateriaNombre { get; set; } = string.Empty;
    public List<string> Companeros { get; set; } = new();
}