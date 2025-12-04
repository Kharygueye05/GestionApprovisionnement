using Microsoft.AspNetCore.Mvc;
using Models;
using Services;

namespace GesApprvWeb.Controllers
{
    public class ApprovisionnementController : Controller
    {
        private readonly IApprovisionnementService _approService;
        private readonly IFournisseurService _fournService;
        private readonly IArticleService _articleService;
        private readonly ILogger<ApprovisionnementController> _logger;

        public ApprovisionnementController(
            IApprovisionnementService approService,
            IFournisseurService fournService,
            IArticleService articleService,
            ILogger<ApprovisionnementController> logger)
        {
            _approService = approService;
            _fournService = fournService;
            _articleService = articleService;
            _logger = logger;
        }

        // GET: /Approvisionnement
        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var approvisionnements = _approService.GetAllApprovisionnements();
                return View(approvisionnements);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la récupération : {ex.Message}");
                return View(new List<Approvisionnement>());
            }
        }

        // GET: /Approvisionnement/Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Fournisseurs = _fournService.GetAllFournisseurs();
            ViewBag.Articles = _articleService.GetAllArticles();
            return View(new Approvisionnement());
        }

        // POST: /Approvisionnement/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Approvisionnement approvisionnement)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _approService.Create(approvisionnement);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Erreur lors de la création : {ex.Message}");
                    ModelState.AddModelError("", "Impossible de créer l'approvisionnement.");
                }
            }

            // Recharger les listes si validation échoue
            ViewBag.Fournisseurs = _fournService.GetAllFournisseurs();
            ViewBag.Articles = _articleService.GetAllArticles();
            return View(approvisionnement);
        }
    }
}
