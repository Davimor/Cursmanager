using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursmanager.Models
{
    public class SacramentoAlumno
    {
        public int Id { get; set; }

        // --- RELACIÓN CON EL ALUMNO ---
        [Required]
        public int AlumnoId { get; set; }

        [ForeignKey("AlumnoId")]
        public virtual Alumno? Alumno { get; set; }
        // ------------------------------

        [Required(ErrorMessage = "Debes seleccionar el tipo de sacramento")]
        [Display(Name = "Sacramento")]
        public TipoSacramento Tipo { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de celebración")]
        public DateTime? Fecha { get; set; }

        [Display(Name = "Parroquia o Lugar")]
        [MaxLength(150)]
        public string? Lugar { get; set; }

        // Un extra muy útil en los archivos parroquiales
        [Display(Name = "Celebrante (Sacerdote)")]
        [MaxLength(150)]
        public string? Celebrante { get; set; }

        [Display(Name = "Observaciones / Libro y Folio")]
        [MaxLength(250)]
        public string? Observaciones { get; set; }
    }
}