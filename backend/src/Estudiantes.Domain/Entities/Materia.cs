namespace Estudiantes.Domain.Entities;

public class Materia
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int Creditos { get; set; } = 3;
    public int ProfesorId { get; set; }
    public bool Activo { get; set; } = true;

    public Profesor? Profesor { get; set; }
    public ICollection<EstudianteMateria> EstudianteMaterias { get; set; } = new List<EstudianteMateria>();
}