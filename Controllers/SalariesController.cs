using DESKTOP_HGMOAAO.Data;
using DESKTOP_HGMOAAO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_HGMOAAO.Controllers
{
    public class SalariesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<SalariesController> _logger;

        public SalariesController(AppDbContext context, ILogger<SalariesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var liste = await _context.Salaries
                    .Include(s => s.Departement)
                    .AsNoTracking()
                    .OrderBy(s => s.Nom)
                    .ThenBy(s => s.Prenom)
                    .ToListAsync();

                return View(liste);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement de la liste des salariés impossible.");
                TempData["Erreur"] = "Impossible de charger les salariés.";
                return View(new List<Salarie>());
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var salarie = await _context.Salaries
                    .Include(s => s.Departement)
                    .Include(s => s.Projets)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (salarie == null) return NotFound();

                return View(salarie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Détail du salarié {Id} introuvable.", id);
                TempData["Erreur"] = "Impossible d'afficher ce salarié.";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Create()
        {
            await ChargerDepartementsAsync();
            return View(new Salarie());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Matricule,Nom,Prenom,Email,DateEmbauche,Salaire,Poste,DepartementId")] Salarie salarie)
        {
            if (!ModelState.IsValid)
            {
                await ChargerDepartementsAsync(salarie.DepartementId);
                return View(salarie);
            }

            try
            {
                _context.Add(salarie);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Salarié ajouté avec succès.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Insertion du salarié {Matricule} refusée.", salarie.Matricule);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce matricule existe déjà.");
                await ChargerDepartementsAsync(salarie.DepartementId);
                return View(salarie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue à l'ajout d'un salarié.");
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                await ChargerDepartementsAsync(salarie.DepartementId);
                return View(salarie);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var salarie = await _context.Salaries.FindAsync(id);
                if (salarie == null) return NotFound();

                await ChargerDepartementsAsync(salarie.DepartementId);
                return View(salarie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du salarié {Id} pour modification impossible.", id);
                TempData["Erreur"] = "Impossible de modifier ce salarié.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Matricule,Nom,Prenom,Email,DateEmbauche,Salaire,Poste,DepartementId")] Salarie modele)
        {
            if (id != modele.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await ChargerDepartementsAsync(modele.DepartementId);
                return View(modele);
            }

            try
            {
                var existant = await _context.Salaries.FindAsync(id);
                if (existant == null) return NotFound();

                existant.Matricule = modele.Matricule;
                existant.Nom = modele.Nom;
                existant.Prenom = modele.Prenom;
                existant.Email = modele.Email;
                existant.DateEmbauche = modele.DateEmbauche;
                existant.Salaire = modele.Salaire;
                existant.Poste = modele.Poste;
                existant.DepartementId = modele.DepartementId;

                await _context.SaveChangesAsync();

                TempData["Succes"] = "Salarié modifié avec succès.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Conflit de concurrence sur le salarié {Id}.", id);
                ModelState.AddModelError(string.Empty, "L'enregistrement a été modifié entre-temps. Rechargez la page.");
                await ChargerDepartementsAsync(modele.DepartementId);
                return View(modele);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Mise à jour du salarié {Id} refusée.", id);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce matricule est déjà utilisé.");
                await ChargerDepartementsAsync(modele.DepartementId);
                return View(modele);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue à la modification du salarié {Id}.", id);
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                await ChargerDepartementsAsync(modele.DepartementId);
                return View(modele);
            }
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var salarie = await _context.Salaries
                    .Include(s => s.Departement)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (salarie == null) return NotFound();

                return View(salarie);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du salarié {Id} pour suppression impossible.", id);
                TempData["Erreur"] = "Impossible de supprimer ce salarié.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var salarie = await _context.Salaries.FindAsync(id);
                if (salarie == null) return NotFound();

                _context.Salaries.Remove(salarie);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Salarié supprimé.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Suppression du salarié {Id} refusée par la base.", id);
                TempData["Erreur"] = "Suppression impossible : ce salarié est responsable d'un projet.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue à la suppression du salarié {Id}.", id);
                TempData["Erreur"] = "Une erreur inattendue est survenue.";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task ChargerDepartementsAsync(int? selection = null)
        {
            var departements = await _context.Departements
                .AsNoTracking()
                .OrderBy(d => d.Nom)
                .ToListAsync();

            ViewBag.Departements = new SelectList(departements, "Id", "Nom", selection);
        }
    }
}
