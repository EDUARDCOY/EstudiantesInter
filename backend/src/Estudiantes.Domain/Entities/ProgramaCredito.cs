namespace Estudiantes.Domain.Entities;

public class ProgramaCredito
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int CreditosRequeridos { get; set; }
    public bool Activo { get; set; } = true;

    public ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
}