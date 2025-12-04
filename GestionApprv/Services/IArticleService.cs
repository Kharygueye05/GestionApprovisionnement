using Models;

namespace Services
{
    public interface IArticleService
    {
        IEnumerable<Article> GetAllArticles();
        Article GetById(int id);
    }
}
