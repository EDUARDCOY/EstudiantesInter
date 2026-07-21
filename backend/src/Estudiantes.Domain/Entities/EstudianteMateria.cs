namespace Estudiantes.Domain.Entities;

public class EstudianteMateria
{
    public int EstudianteId { get; set; }
    public int MateriaId { get; set; }
    public DateTime FechaInscripcion { get; set; }

    public Estudiante? Estudiante { get; set; }
    public Materia? Materia { get; set; }
}