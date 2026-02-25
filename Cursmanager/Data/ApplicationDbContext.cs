using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Models; // Asegúrate que este sea el nombre de tu proyecto

namespace Cursmanager.Data
{
    public class ApplicationDbContext : IdentityDbContext<UsuarioPersonalizado>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Aquí le decimos a la DB que cree estas tablas
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Aula> Aulas { get; set; }
        public DbSet<Clase> Clases { get; set; }
        public DbSet<Etapa> Etapas { get; set; }
        public DbSet<AsignacionAlumno> AsignacionesAlumnos { get; set; }
        public DbSet<Contacto> Contactos { get; set; }
        public DbSet<Matricula> Matriculas { get; set; }
        public DbSet<Sesion> Sesiones { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Evitar que el borrado de una Clase borre en cascada las Asignaciones
            builder.Entity<AsignacionAlumno>()
                .HasOne(a => a.Clase)
                .WithMany(c => c.Asignaciones)
                .HasForeignKey(a => a.ClaseId)
                .OnDelete(DeleteBehavior.Restrict); 

            // Evitar que el borrado de un Alumno borre en cascada las Asignaciones
            builder.Entity<AsignacionAlumno>()
                .HasOne(a => a.Alumno)
                .WithMany(a => a.Asignaciones)
                .HasForeignKey(a => a.AlumnoId)
                .OnDelete(DeleteBehavior.Cascade); 

            builder.Entity<Contacto>()
                .HasOne(c => c.Alumno)
                .WithMany(a => a.Contactos)
                .HasForeignKey(c => c.AlumnoId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Asistencia>()
                .HasOne(a => a.Alumno)
                .WithMany(al => al.Asistencias)
                .HasForeignKey(a => a.AlumnoId)
                .OnDelete(DeleteBehavior.Restrict); // Evita borrar al alumno si borras la asistencia
        }

    }
}