namespace Cursmanager.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalAlumnosGlobal { get; set; } // Todos los de la base de datos
        public int TotalMatriculadosCurso { get; set; } // Solo este año
        public int TotalClasesCurso { get; set; }
        public string NombreCursoActivo { get; set; }

        public List<Alumno> UltimosAlumnos { get; set; }
        public List<Clase> ClasesDelCurso { get; set; }
    }
}
