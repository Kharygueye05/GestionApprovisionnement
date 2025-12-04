using Microsoft.AspNetCore.Mvc;
using Models;
using Services;

namespace GesApprvWeb.Controllers
{
    public class ArticleController : Controller
    {
        private readonly IArticleService _articleService;
        private readonly ILogger<ArticleController> _logger;

        public ArticleController(IArticleService articleService, ILogger<ArticleController> logger)
        {
            _articleService = articleService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            try
            {
                var articles = _articleService.GetAllArticles();
                return View(articles);
            }
            catch (Exception)
            {
                _logger.LogError("Erreur lors de la récupération des articles.");
                return View(new List<Article>());
            }
        }

        [HttpPost]
        public IActionResult Create()
        {
            return View();
        }
    }
}
