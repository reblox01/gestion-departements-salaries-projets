using DESKTOP_HGMOAAO.Data;
using DESKTOP_HGMOAAO.Models;
using DESKTOP_HGMOAAO.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_HGMOAAO.Controllers
{
    public class ProjetsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProjetsController> _logger;

        public ProjetsController(AppDbContext context, ILogger<ProjetsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Projets  -> recherche avancée sur TOUS les attributs
        public async Task<IActionResult> Index(ProjetSearchViewModel vm)
        {
            try
            {
                IQueryable<Projet> query = _context.Projets
                    .Include(p => p.Responsable)
                    .AsNoTracking();

                // --- Chaîne / texte ---
                if (!string.IsNullOrWhiteSpace(vm.Code))
                    query = query.Where(p => p.Code.Contains(vm.Code.Trim()));

                if (!string.IsNullOrWhiteSpace(vm.Nom))
                    query = query.Where(p => p.Nom.Contains(vm.Nom.Trim()));

                if (!string.IsNullOrWhiteSpace(vm.Description))
                    query = query.Where(p => p.Description != null && p.Description.Contains(vm.Description.Trim()));

                if (!string.IsNullOrWhiteSpace(vm.Statut))
                    query = query.Where(p => p.Statut == vm.Statut);

                // --- Dates ---
                if (vm.DateDebutDu.HasValue)
                    query = query.Where(p => p.DateDebut >= vm.DateDebutDu.Value);

                if (vm.DateDebutAu.HasValue)
                    query = query.Where(p => p.DateDebut <= vm.DateDebutAu.Value);

                if (vm.DateFinDu.HasValue)
                    query = query.Where(p => p.DateFin.HasValue && p.DateFin.Value >= vm.DateFinDu.Value);

                if (vm.DateFinAu.HasValue)
                    query = query.Where(p => p.DateFin.HasValue && p.DateFin.Value <= vm.DateFinAu.Value);

                // --- Budget ---
                if (vm.BudgetMin.HasValue)
                    query = query.Where(p => p.Budget >= vm.BudgetMin.Value);

                if (vm.BudgetMax.HasValue)
                    query = query.Where(p => p.Budget <= vm.BudgetMax.Value);

                // --- Clé étrangère ---
                if (vm.ResponsableId.HasValue)
                    query = query.Where(p => p.ResponsableId == vm.ResponsableId.Value);

                // Le filtrage est exécuté par SQL Server : un seul SELECT
                if (vm.Id.HasValue)
                    query = query.Where(p => p.Id == vm.Id.Value);

                vm.Resultats = await query.OrderBy(p => p.Code).ToListAsync();

                await ChargerListesAsync(vm);
                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Échec de la recherche avancée des projets.");
                TempData["Erreur"] = "La recherche a échoué. Vérifiez les critères saisis.";
                await ChargerListesAsync(vm);
                return View(vm);
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var projet = await _context.Projets
                    .Include(p => p.Responsable)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (projet == null) return NotFound();

                return View(projet);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Détail du projet {Id} introuvable.", id);
                TempData["Erreur"] = "Impossible d'afficher ce projet.";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Create()
        {
            await ChargerListesAsync();
            return View(new Projet { DateDebut = DateTime.Today, Statut = "En cours" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Code,Nom,DateDebut,DateFin,Budget,Statut,Description,ResponsableId")] Projet projet)
        {
            if (projet.DateFin.HasValue && projet.DateFin.Value < projet.DateDebut)
                ModelState.AddModelError(nameof(projet.DateFin),
                    "La date de fin doit être postérieure à la date de début.");

            if (!ModelState.IsValid)
            {
                await ChargerListesAsync();
                return View(projet);
            }

            try
            {
                _context.Add(projet);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Projet ajouté avec succès.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Insertion du projet {Code} refusée.", projet.Code);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce code projet existe déjà.");
                await ChargerListesAsync();
                return View(projet);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue à l'ajout d'un projet.");
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                await ChargerListesAsync();
                return View(projet);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var projet = await _context.Projets.FindAsync(id);
                if (projet == null) return NotFound();

                await ChargerListesAsync();
                return View(projet);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du projet {Id} pour modification impossible.", id);
                TempData["Erreur"] = "Impossible de modifier ce projet.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Code,Nom,DateDebut,DateFin,Budget,Statut,Description,ResponsableId")] Projet modele)
        {
            if (id != modele.Id) return NotFound();

            if (modele.DateFin.HasValue && modele.DateFin.Value < modele.DateDebut)
                ModelState.AddModelError(nameof(modele.DateFin),
                    "La date de fin doit être postérieure à la date de début.");

            if (!ModelState.IsValid)
            {
                await ChargerListesAsync();
                return View(modele);
            }

            try
            {
                var existant = await _context.Projets.FindAsync(id);
                if (existant == null) return NotFound();

                existant.Code = modele.Code;
                existant.Nom = modele.Nom;
                existant.DateDebut = modele.DateDebut;
                existant.DateFin = modele.DateFin;
                existant.Budget = modele.Budget;
                existant.Statut = modele.Statut;
                existant.Description = modele.Description;
                existant.ResponsableId = modele.ResponsableId;

                await _context.SaveChangesAsync();

                TempData["Succes"] = "Projet modifié avec succès.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Conflit de concurrence sur le projet {Id}.", id);
                ModelState.AddModelError(string.Empty, "L'enregistrement a été modifié entre-temps. Rechargez la page.");
                await ChargerListesAsync();
                return View(modele);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Mise à jour du projet {Id} refusée.", id);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce code projet est déjà utilisé.");
                await ChargerListesAsync();
                return View(modele);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue à la modification du projet {Id}.", id);
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                await ChargerListesAsync();
                return View(modele);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var projet = await _context.Projets
                    .Include(p => p.Responsable)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (projet == null) return NotFound();

                return View(projet);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du projet {Id} pour suppression impossible.", id);
                TempData["Erreur"] = "Impossible de supprimer ce projet.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var projet = await _context.Projets.FindAsync(id);
                if (projet == null) return NotFound();

                _context.Projets.Remove(projet);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Projet supprimé.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Suppression du projet {Id} refusée par la base.", id);
                TempData["Erreur"] = "Suppression impossible : ce projet est référencé.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue à la suppression du projet {Id}.", id);
                TempData["Erreur"] = "Une erreur inattendue est survenue.";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ChargerListesAsync(ProjetSearchViewModel? vm = null)
        {
            var responsables = await _context.Salaries
                .AsNoTracking()
                .OrderBy(s => s.Nom).ThenBy(s => s.Prenom)
                .ToListAsync();

            if (vm != null)
            {
                vm.Responsables = responsables
                    .Select(s => new SelectListItem($"{s.Nom} {s.Prenom}", s.Id.ToString()))
                    .ToList();

                vm.Statuts = Projet.Statuts
                    .Select(s => new SelectListItem(s, s))
                    .ToList();
            }
            else
            {
                ViewBag.Responsables = new SelectList(responsables, "Id", "NomComplet");
            }
        }
    }
}
