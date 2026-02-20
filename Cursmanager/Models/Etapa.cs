using System.ComponentModel.DataAnnotations;
namespace Cursmanager.Models
{
    public class Etapa
    {
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; } // Ej: "Comunión", "Confirmación"
        public string Color { get; set; }  // Para diferenciar visualmente en el Dashboard (ej: #blue, #green)

        // Relación: Una etapa tiene muchas clases
        public List<Clase> Clases { get; set; } = new List<Clase>();
    }
}
