namespace Cursmanager.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; } // Ej: "2024-2025"
        public bool Activo { get; set; }
        // Añade esto a Curso, Aula y Clase
        public bool IsDeleted { get; set; } = false;
        public DateTime? FechaEliminacion { get; set; }
    }
}
