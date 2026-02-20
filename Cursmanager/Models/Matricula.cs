using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursmanager.Models
{
    public class Matricula
    {
        public int Id { get; set; }

        public int AlumnoId { get; set; }
        [ForeignKey("AlumnoId")]
        public Alumno? Alumno { get; set; }

        public int CursoId { get; set; }
        [ForeignKey("CursoId")]
        public Curso? Curso { get; set; }

        [Display(Name = "Etapa Pastoral")]
        public int EtapaId { get; set; }
        [ForeignKey("EtapaId")]
        public Etapa? Etapa { get; set; }

        [Display(Name = "Fecha de Matrícula")]
        public DateTime FechaMatricula { get; set; } = DateTime.Now;
    }
}