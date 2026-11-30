using DESKTOP_HGMOAAO.Data;
using DESKTOP_HGMOAAO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_HGMOAAO.Controllers
{
    public class DepartementsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<DepartementsController> _logger;

        public DepartementsController(AppDbContext context, ILogger<DepartementsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: /Departements
        public async Task<IActionResult> Index()
        {
            try
            {
                var liste = await _context.Departements
                    .Include(d => d.Salaries)
                    .AsNoTracking()
                    .OrderBy(d => d.Nom)
                    .ToListAsync();

                return View(liste);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement de la liste des départements impossible.");
                TempData["Erreur"] = "Impossible de charger les départements.";
                return View(new List<Departement>());
            }
        }

        // GET: /Departements/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var departement = await _context.Departements
                    .Include(d => d.Salaries)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (departement == null) return NotFound();

                return View(departement);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Détail du département {Id} introuvable.", id);
                TempData["Erreur"] = "Impossible d'afficher ce département.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: /Departements/Create
        public IActionResult Create() => View(new Departement());

        // POST: /Departements/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Code,Nom,Ville")] Departement departement)
        {
            if (!ModelState.IsValid) return View(departement);

            try
            {
                _context.Add(departement);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Département ajouté avec succès.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Insertion du département {Code} refusée.", departement.Code);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce code existe déjà.");
                return View(departement);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue à l'ajout d'un département.");
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                return View(departement);
            }
        }

        // GET: /Departements/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var departement = await _context.Departements.FindAsync(id);
                if (departement == null) return NotFound();

                return View(departement);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du département {Id} pour modification impossible.", id);
                TempData["Erreur"] = "Impossible de modifier ce département.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Departements/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Nom,Ville")] Departement modele)
        {
            if (id != modele.Id) return NotFound();
            if (!ModelState.IsValid) return View(modele);

            try
            {
                var existant = await _context.Departements.FindAsync(id);
                if (existant == null) return NotFound();

                existant.Code = modele.Code;
                existant.Nom = modele.Nom;
                existant.Ville = modele.Ville;

                await _context.SaveChangesAsync();

                TempData["Succes"] = "Département modifié avec succès.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Conflit de concurrence sur le département {Id}.", id);
                ModelState.AddModelError(string.Empty, "L'enregistrement a été modifié entre-temps. Rechargez la page.");
                return View(modele);
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Mise à jour du département {Id} refusée.", id);
                ModelState.AddModelError(string.Empty, "Enregistrement impossible : ce code est déjà utilisé.");
                return View(modele);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue à la modification du département {Id}.", id);
                ModelState.AddModelError(string.Empty, "Une erreur inattendue est survenue.");
                return View(modele);
            }
        }

        // GET: /Departements/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            try
            {
                var departement = await _context.Departements
                    .Include(d => d.Salaries)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (departement == null) return NotFound();

                return View(departement);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Chargement du département {Id} pour suppression impossible.", id);
                TempData["Erreur"] = "Impossible de supprimer ce département.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Departements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var departement = await _context.Departements
                    .Include(d => d.Salaries)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (departement == null) return NotFound();

                // Règle métier : on ne supprime pas un département qui contient des salariés
                if (departement.Salaries.Any())
                {
                    TempData["Erreur"] = "Suppression refusée : ce département contient des salariés.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Departements.Remove(departement);
                await _context.SaveChangesAsync();

                TempData["Succes"] = "Département supprimé.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Suppression du département {Id} refusée par la base.", id);
                TempData["Erreur"] = "Suppression impossible : cet enregistrement est référencé.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue à la suppression du département {Id}.", id);
                TempData["Erreur"] = "Une erreur inattendue est survenue.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
