using Cursmanager.Models;

namespace Cursmanager.Models.ViewModels
{
    public class FichaAlumnoViewModel
    {
        // El alumno completo para rellenar tu formulario izquierdo
        public Alumno Alumno { get; set; }

        // --- ESTADÍSTICAS DE ASISTENCIA ---
        public int TotalClasesEsteCurso { get; set; }
        public int FaltasEsteCurso { get; set; }
        public int AsistenciasEsteCurso { get; set; }

        public int PorcentajeAsistencia
        {
            get
            {
                if (TotalClasesEsteCurso == 0) return 0;
                return (AsistenciasEsteCurso * 100) / TotalClasesEsteCurso;
            }
        }
    }
}