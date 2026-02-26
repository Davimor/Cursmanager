using System.ComponentModel.DataAnnotations;

namespace Cursmanager.Models
{
    public enum TipoSacramento
    {
        [Display(Name = "Bautismo")]
        Bautismo,

        [Display(Name = "Reconciliación (Confesión)")]
        Reconciliacion,

        [Display(Name = "Primera Comunión")]
        PrimeraComunion,

        [Display(Name = "Confirmación")]
        Confirmacion,

        [Display(Name = "Matrimonio")]
        Matrimonio,

        [Display(Name = "Otro")]
        Otro
    }
}