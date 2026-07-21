using Estudiantes.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Estudiantes.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Profesor> Profesores => Set<Profesor>();
    public DbSet<Materia> Materias => Set<Materia>();
    public DbSet<ProgramaCredito> ProgramasCredito => Set<ProgramaCredito>();
    public DbSet<EstudianteMateria> EstudianteMaterias => Set<EstudianteMateria>();
    public DbSet<UsuarioSistema> UsuariosSistema => Set<UsuarioSistema>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.ToTable("estudiantes");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Documento).HasColumnName("documento").HasMaxLength(20).IsRequired();
            entity.Property(x => x.Nombres).HasColumnName("nombres").HasMaxLength(120).IsRequired();
            entity.Property(x => x.Apellidos).HasColumnName("apellidos").HasMaxLength(120).IsRequired();
            entity.Property(x => x.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
            entity.Property(x => x.FechaNacimiento).HasColumnName("fecha_nacimiento");
            entity.Property(x => x.ProgramaCreditoId).HasColumnName("programa_credito_id");
            entity.Property(x => x.FechaRegistro).HasColumnName("fecha_registro");
            entity.Property(x => x.Activo).HasColumnName("activo");

            entity.HasIndex(x => x.Documento).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();

            entity.HasOne(x => x.ProgramaCredito)
                .WithMany(x => x.Estudiantes)
                .HasForeignKey(x => x.ProgramaCreditoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Profesor>(entity =>
        {
            entity.ToTable("profesores");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.NombreCompleto).HasColumnName("nombre_completo").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Activo).HasColumnName("activo");
            entity.HasIndex(x => x.Email).IsUnique();
        });

        modelBuilder.Entity<ProgramaCredito>(entity =>
        {
            entity.ToTable("programas_credito");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(120).IsRequired();
            entity.Property(x => x.Descripcion).HasColumnName("descripcion").HasMaxLength(500);
            entity.Property(x => x.CreditosRequeridos).HasColumnName("creditos_requeridos").IsRequired();
            entity.Property(x => x.Activo).HasColumnName("activo");
            entity.HasIndex(x => x.Nombre).IsUnique();
        });

        modelBuilder.Entity<Materia>(entity =>
        {
            entity.ToTable("materias");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Codigo).HasColumnName("codigo").HasMaxLength(20).IsRequired();
            entity.Property(x => x.Nombre).HasColumnName("nombre").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Creditos).HasColumnName("creditos").HasDefaultValue(3);
            entity.Property(x => x.ProfesorId).HasColumnName("profesor_id");
            entity.Property(x => x.Activo).HasColumnName("activo");

            entity.HasIndex(x => x.Codigo).IsUnique();

            entity.HasOne(x => x.Profesor)
                .WithMany(x => x.Materias)
                .HasForeignKey(x => x.ProfesorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EstudianteMateria>(entity =>
        {
            entity.ToTable("estudiante_materias");
            entity.HasKey(x => new { x.EstudianteId, x.MateriaId });

            entity.Property(x => x.EstudianteId).HasColumnName("estudiante_id");
            entity.Property(x => x.MateriaId).HasColumnName("materia_id");
            entity.Property(x => x.FechaInscripcion).HasColumnName("fecha_inscripcion");

            entity.HasOne(x => x.Estudiante)
                .WithMany(x => x.EstudianteMaterias)
                .HasForeignKey(x => x.EstudianteId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Materia)
                .WithMany(x => x.EstudianteMaterias)
                .HasForeignKey(x => x.MateriaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.MateriaId);
        });

        modelBuilder.Entity<UsuarioSistema>(entity =>
        {
            entity.ToTable("usuarios_sistema");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.EstudianteId).HasColumnName("estudiante_id");
            entity.Property(x => x.UserName).HasColumnName("username").HasMaxLength(60).IsRequired();
            entity.Property(x => x.NombreCompleto).HasColumnName("nombre_completo").HasMaxLength(150).IsRequired();
            entity.Property(x => x.Email).HasColumnName("email").HasMaxLength(150).IsRequired();
            entity.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(500).IsRequired();
            entity.Property(x => x.Rol).HasColumnName("rol").HasMaxLength(50).IsRequired();
            entity.Property(x => x.Activo).HasColumnName("activo");
            entity.Property(x => x.FechaCreacion).HasColumnName("fecha_creacion");

            entity.HasIndex(x => x.UserName).IsUnique();
            entity.HasIndex(x => x.Email).IsUnique();
            entity.HasIndex(x => x.EstudianteId).IsUnique();

            entity.HasOne(x => x.Estudiante)
                .WithMany()
                .HasForeignKey(x => x.EstudianteId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}