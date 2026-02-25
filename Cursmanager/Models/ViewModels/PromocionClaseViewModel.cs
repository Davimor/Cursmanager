namespace Cursmanager.Models.ViewModels
{
    public class PromocionClaseViewModel
    {
        public int ClaseOrigenId { get; set; }
        public string NombreClaseOrigen { get; set; }

        // Dónde los vamos a meter
        public int CursoDestinoId { get; set; }
        public int EtapaDestinoId { get; set; }

        // La lista de niños con su checkbox
        public List<AlumnoPromocionItem> Alumnos { get; set; } = new List<AlumnoPromocionItem>();
    }

    public class AlumnoPromocionItem
    {
        public int AlumnoId { get; set; }
        public string NombreCompleto { get; set; }
        public bool Seleccionado { get; set; } = true; // El check vendrá marcado por defecto
    }
}