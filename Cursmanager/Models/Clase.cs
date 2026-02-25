using System.ComponentModel.DataAnnotations;

namespace Cursmanager.Models
{

    public class Clase
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; } // Ej: "Matemáticas - Sección A"

        // Relación con el Curso (Año escolar)
        public int CursoId { get; set; }
        public Curso? Curso { get; set; }

        // Relación con el Aula (Lugar físico)
        public int? AulaId { get; set; }
        public Aula? Aula { get; set; }

        public int EtapaId { get; set; }
        public Etapa? Etapa { get; set; } // <-- NUEVO NIVEL

        // Relación con el Maestro (Usuario con rol Maestro)
        public string? TutorId { get; set; }
        public UsuarioPersonalizado? Tutor { get; set; }

        // Lista de alumnos asignados a esta clase
        public ICollection<AsignacionAlumno> Asignaciones { get; set; } = new List<AsignacionAlumno>();
        // Añade esto a Curso, Aula y Clase
        public bool IsDeleted { get; set; } = false;
        public DateTime? FechaEliminacion { get; set; }

        public virtual ICollection<Sesion> Sesiones { get; set; } = new List<Sesion>();
    }
}
