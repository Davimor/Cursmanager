namespace Cursmanager.Models
{
    public class Contacto
    {
        public int Id { get; set; }

        // Relación con el Alumno (FK)
        public int AlumnoId { get; set; }
        public Alumno? Alumno { get; set; }

        public string Relacion { get; set; } // Padre, Madre, Tutor, etc.
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string? Email { get; set; }
        public string? Direccion { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}