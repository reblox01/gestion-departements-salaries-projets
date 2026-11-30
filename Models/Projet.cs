using System.ComponentModel.DataAnnotations;

namespace DESKTOP_HGMOAAO.Models
{
    public class Projet
    {
        public static readonly string[] Statuts = { "En cours", "Terminé", "Suspendu", "Annulé" };

        public int Id { get; set; }

        [Required(ErrorMessage = "Le code est obligatoire.")]
        [StringLength(15)]
        [Display(Name = "Code projet")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(120)]
        [Display(Name = "Intitulé du projet")]
        public string Nom { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        public DateTime DateDebut { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Date de fin")]
        public DateTime? DateFin { get; set; }

        [Range(0, 999_999_999, ErrorMessage = "Budget invalide.")]
        [Display(Name = "Budget (DT)")]
        public decimal Budget { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Statut")]
        public string Statut { get; set; } = "En cours";

        [StringLength(500)]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Responsable")]
        public int? ResponsableId { get; set; }

        public Salarie? Responsable { get; set; }
    }
}
