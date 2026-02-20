using System.ComponentModel.DataAnnotations.Schema;

namespace Cursmanager.Models
{
    public class AsignacionAlumno
    {
        public int Id { get; set; }

        // El alumno (que en este sistema también es un usuario o un registro aparte)
        // Para simplificar, usaremos la misma tabla de usuarios
        public int AlumnoId { get; set; }
        [ForeignKey("AlumnoId")]
        public Alumno? Alumno { get; set; }

        public int ClaseId { get; set; }
        [ForeignKey("ClaseId")]
        public Clase? Clase { get; set; }

        public DateTime FechaInscripcion { get; set; } = DateTime.Now;
    }
}
