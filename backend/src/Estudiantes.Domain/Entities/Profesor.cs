namespace Estudiantes.Domain.Entities;

public class Profesor
{
    public int Id { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public ICollection<Materia> Materias { get; set; } = new List<Materia>();
}