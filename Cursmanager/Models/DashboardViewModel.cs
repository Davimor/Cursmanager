namespace Cursmanager.Models
{
    public class DashboardViewModel
    {
        public int TotalAlumnos { get; set; }
        public int TotalClases { get; set; }
        public int TotalAsignaciones { get; set; }
        public List<Alumno> UltimosAlumnos { get; set; }
        public List<Clase> ClasesPopulares { get; set; }
    }
}
