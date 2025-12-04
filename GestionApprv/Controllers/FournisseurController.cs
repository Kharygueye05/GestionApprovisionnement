using Microsoft.AspNetCore.Mvc;
using Models;
using Services;

namespace GesApprvWeb.Controllers
{
    public class FournisseurController : Controller
    {
        private readonly IFournisseurService _fournisseurService;
        private readonly ILogger<FournisseurController> _logger;

        public FournisseurController(IFournisseurService fournisseurService, ILogger<FournisseurController> logger)
        {
            _fournisseurService = fournisseurService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var fournisseurs = _fournisseurService.GetAllFournisseurs();
                return View(fournisseurs);
            }
            catch (Exception)
            {
                _logger.LogError("Erreur lors de la récupération des fournisseurs.");
                return View(new List<Fournisseur>());
            }
        }

        [HttpPost]
        public IActionResult Create()
        {
            return View();
        }
    }
}
