using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cursmanager.Models
{
    public class Sesion
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El tema o descripción es obligatorio")]
        [MaxLength(200)]
        public string Tema { get; set; }

        [Required]
        public int ClaseId { get; set; }

        [ForeignKey("ClaseId")]
        public virtual Clase Clase { get; set; }

        public virtual ICollection<Asistencia> Asistencias { get; set; } = new List<Asistencia>();
    }
}