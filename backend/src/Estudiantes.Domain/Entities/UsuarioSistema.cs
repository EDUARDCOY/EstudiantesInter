namespace Estudiantes.Domain.Entities;

public class UsuarioSistema
{
    public int Id { get; set; }
    public int? EstudianteId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Rol { get; set; } = "Admin";
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; }

    public Estudiante? Estudiante { get; set; }
}
