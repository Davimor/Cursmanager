using System.ComponentModel.DataAnnotations.Schema;

namespace Cursmanager.Models
{
    public class Alumno
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Ape1 { get; set; }
        public string Ape2 { get; set; }
        public string Email { get; set; }
        public string? Direccion { get; set; }
        public string? Observaciones { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public bool IsDeleted { get; set; } = false; // Para el borrado lógico

        public DateTime? FechaComunion { get; set; }
        public DateTime? FechaConfirmacion { get; set; }

        // Propiedades calculadas útiles
        public bool HaHechoComunion => FechaComunion.HasValue;
        public bool HaHechoConfirmacion => FechaConfirmacion.HasValue;

        public List<Matricula> Matriculas { get; set; } = new List<Matricula>();
        public virtual ICollection<Contacto>? Contactos { get; set; }
        [InverseProperty("Alumno")]
        public virtual ICollection<AsignacionAlumno> Asignaciones { get; set; } =  new List<AsignacionAlumno>();
        public virtual ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
    }
}
