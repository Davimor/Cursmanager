using System.ComponentModel.DataAnnotations;
namespace Cursmanager.Models
{
    public class Curso
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; } // Ej: "2024-2025"
        public bool Activo { get; set; }
        // Añade esto a Curso, Aula y Clase
        public bool IsDeleted { get; set; } = false;
        public DateTime? FechaEliminacion { get; set; }

        public List<Matricula> Matriculas { get; set; } = new List<Matricula>();
        public List<Clase> Clases { get; set; } = new List<Clase>();
    }
}
