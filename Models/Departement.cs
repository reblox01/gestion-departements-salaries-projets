using System.ComponentModel.DataAnnotations;

namespace DESKTOP_HGMOAAO.Models
{
    public class Departement
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le code est obligatoire.")]
        [StringLength(10, ErrorMessage = "10 caractères maximum.")]
        [Display(Name = "Code")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100)]
        [Display(Name = "Nom du département")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Ville")]
        public string? Ville { get; set; }

        public ICollection<Salarie> Salaries { get; set; } = new List<Salarie>();
    }
}
