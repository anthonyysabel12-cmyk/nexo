using System.ComponentModel.DataAnnotations;

namespace Core.Domain.Enums
{
    public enum Specialty
    {
        [Display(Name = "Not Specified")]
        None = 0,

        [Display(Name = "Plomeria")]
        Plumbing = 1,

        [Display(Name = "Electricidad")]
        Electrical = 2,

        [Display(Name = "Carpinteria")]
        Carpentry = 3,

        [Display(Name = "Limpieza")]
        HomeCleaning = 4,

        [Display(Name = "Mecanica")]
        AutomotiveRepair = 5,

        [Display(Name = "Otro")]
        Other = 99
    }
}
