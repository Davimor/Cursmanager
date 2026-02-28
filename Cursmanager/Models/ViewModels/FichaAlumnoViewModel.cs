using Cursmanager.Models;

namespace Cursmanager.Models.ViewModels
{
    public class FichaAlumnoViewModel
    {
        // El alumno principal para rellenar el formulario de edición
        public Alumno Alumno { get; set; }

        // La nueva lista que contiene la matrícula junto con sus notas/asistencia
        public List<MatriculaConEstadisticas> HistorialAcademico { get; set; } = new List<MatriculaConEstadisticas>();
    }


    public class MatriculaConEstadisticas
    {
        public Matricula Matricula { get; set; }
        public AsignacionAlumno Asignacion { get; set; } // Por si queremos mostrar en qué clase exacta estaba

        public int TotalClases { get; set; }
        public int Faltas { get; set; }
        public int Asistencias { get; set; }

        public int PorcentajeAsistencia
        {
            get
            {
                if (TotalClases == 0) return 0;
                return (Asistencias * 100) / TotalClases;
            }
        }
    }
}