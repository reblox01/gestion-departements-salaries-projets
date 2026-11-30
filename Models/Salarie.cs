using System.ComponentModel.DataAnnotations;

namespace DESKTOP_HGMOAAO.Models
{
    public class Salarie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le matricule est obligatoire.")]
        [StringLength(20)]
        [Display(Name = "Matricule")]
        public string Matricule { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50)]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
        [StringLength(120)]
        [Display(Name = "E-mail")]
        public string? Email { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date d'embauche")]
        public DateTime DateEmbauche { get; set; } = DateTime.Today;

        [Range(0, 1_000_000, ErrorMessage = "Le salaire doit être compris entre 0 et 1 000 000.")]
        [Display(Name = "Salaire (DT)")]
        public decimal Salaire { get; set; }

        [StringLength(60)]
        [Display(Name = "Poste")]
        public string? Poste { get; set; }

        [Display(Name = "Département")]
        public int DepartementId { get; set; }

        public Departement? Departement { get; set; }

        public ICollection<Projet> Projets { get; set; } = new List<Projet>();

        // Propriété calculée : pratique pour les listes déroulantes
        public string NomComplet => $"{Nom} {Prenom}";
    }
}
