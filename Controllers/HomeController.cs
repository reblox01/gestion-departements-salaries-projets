using System.Diagnostics;
using DESKTOP_HGMOAAO.Data;
using DESKTOP_HGMOAAO.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DESKTOP_HGMOAAO.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                ViewBag.NbDepartements = await _context.Departements.CountAsync();
                ViewBag.NbSalaries = await _context.Salaries.CountAsync();
                ViewBag.NbProjets = await _context.Projets.CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du calcul des statistiques du tableau de bord.");
                TempData["Erreur"] = "Les statistiques ne sont pas disponibles.";
            }

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
