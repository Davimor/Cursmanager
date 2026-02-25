using System;
using System.Collections.Generic;

namespace Cursmanager.Models.ViewModels
{
    public class PasarListaViewModel
    {
        public int SesionId { get; set; }
        public int ClaseId { get; set; }
        public string NombreClase { get; set; }
        public DateTime Fecha { get; set; }
        public string Tema { get; set; }

        // Aquí guardamos la lista de todos los niños con su interruptor
        public List<AsistenciaItemViewModel> Alumnos { get; set; } = new List<AsistenciaItemViewModel>();
    }

    // Esta clase representa cada una de las filas (cada niño) de la tabla
    public class AsistenciaItemViewModel
    {
        public int AsistenciaId { get; set; } // Será 0 si es la primera vez que pasamos lista
        public int AlumnoId { get; set; }
        public string NombreCompleto { get; set; }
        public bool Asistio { get; set; }
    }
}
