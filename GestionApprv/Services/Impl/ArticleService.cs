using Data;
using Models;

namespace Services
{
    public class ArticleService : IArticleService
    {
        private readonly GesApprvDbContext _context;
        private readonly ILogger<ArticleService> _logger;

        public ArticleService(GesApprvDbContext context, ILogger<ArticleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Article> GetAllArticles()
        {
            try
            {
                return _context.Articles.OrderBy(a => a.Libelle).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la récupération des articles : {ex.Message}");
                throw;
            }
        }

        public Article GetById(int id)
        {
            try
            {
                return _context.Articles.FirstOrDefault(a => a.Id == id) 
                       ?? throw new Exception("Article non trouvé");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la récupération de l'article : {ex.Message}");
                throw;
            }
        }
    }
}
