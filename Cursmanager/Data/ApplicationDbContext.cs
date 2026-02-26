using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Cursmanager.Models;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Cursmanager.Data
{
    public class ApplicationDbContext : IdentityDbContext<UsuarioPersonalizado>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options,
            IHttpContextAccessor httpContextAccessor): base(options) {
            _httpContextAccessor = httpContextAccessor;
        }

        private string CurrentUserId
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;
                if (user != null && user.Identity != null && user.Identity.IsAuthenticated)
                {
                    return user.FindFirstValue(ClaimTypes.NameIdentifier);
                }
                return null;
            }
        }

        private bool PuedeVerTodo
        {
            get
            {
                var user = _httpContextAccessor.HttpContext?.User;
                if (user != null && user.Identity != null && user.Identity.IsAuthenticated)
                {
                    return user.IsInRole("Admin") || user.IsInRole("Parroco");
                }

                // Si el HttpContext es nulo (ej: estás corriendo un Update-Database en consola), permitimos todo
                // Si hay contexto pero no está logueado (ej: pantalla de Login), por seguridad devolvemos false
                return _httpContextAccessor.HttpContext == null;
            }
        }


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
        public DbSet<SacramentoAlumno> SacramentosAlumnos { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 1. FILTRO GLOBAL PARA CLASES
            builder.Entity<Clase>()
                .HasQueryFilter(c => !c.IsDeleted && (PuedeVerTodo || c.TutorId == CurrentUserId));

            // 2. FILTRO GLOBAL PARA ALUMNOS
            builder.Entity<Alumno>()
                .HasQueryFilter(a => !a.IsDeleted && (PuedeVerTodo || a.Asignaciones.Any(asig => asig.Clase.TutorId == CurrentUserId)));

            // 3. FILTRO GLOBAL PARA MATRÍCULAS
            builder.Entity<Matricula>()
                .HasQueryFilter(m => PuedeVerTodo || m.Alumno.Asignaciones.Any(asig => asig.Clase.TutorId == CurrentUserId));

            // 4. FILTRO GLOBAL PARA SESIONES
            builder.Entity<Sesion>()
                .HasQueryFilter(s => PuedeVerTodo || s.Clase.TutorId == CurrentUserId);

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