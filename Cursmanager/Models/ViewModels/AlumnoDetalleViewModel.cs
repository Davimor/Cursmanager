namespace Cursmanager.Models.ViewModels
{
    public class AlumnoDetalleViewModel
    {
        public int Id { get; set; } // El ID del usuario
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string ClaseActual { get; set; }
        public int? ClaseId { get; set; }
        public int NumContactos { get; set; }
        public string ContactoPrincipal { get; set; }
        public bool EstaMatriculado { get; set; }
        public string EtapaNombre { get; set; }
    }
}