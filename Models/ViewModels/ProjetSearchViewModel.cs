using Microsoft.AspNetCore.Mvc.Rendering;

namespace DESKTOP_HGMOAAO.Models.ViewModels
{
    public class ProjetSearchViewModel
    {
        // ---- Critères : tous les attributs de la classe Projet ----
        public int? Id { get; set; }
        public string? Code { get; set; }
        public string? Nom { get; set; }
        public DateTime? DateDebutDu { get; set; }
        public DateTime? DateDebutAu { get; set; }
        public DateTime? DateFinDu { get; set; }
        public DateTime? DateFinAu { get; set; }
        public decimal? BudgetMin { get; set; }
        public decimal? BudgetMax { get; set; }
        public string? Statut { get; set; }
        public string? Description { get; set; }
        public int? ResponsableId { get; set; }

        // ---- Résultats et listes déroulantes ----
        public List<Projet> Resultats { get; set; } = new();
        public IEnumerable<SelectListItem> Responsables { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> Statuts { get; set; } = new List<SelectListItem>();
    }
}
