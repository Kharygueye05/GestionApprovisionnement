using Data;
using Microsoft.EntityFrameworkCore;
using Models;

namespace Services
{
    public class ApprovisionnementService : IApprovisionnementService
    {
        private readonly GesApprvDbContext _context;
        private readonly ILogger<ApprovisionnementService> _logger;

        public ApprovisionnementService(GesApprvDbContext context, ILogger<ApprovisionnementService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Approvisionnement> GetAllApprovisionnements()
        {
            try
            {
                return _context.Approvisionnements
                    .Include(a => a.Fournisseur)
                    .Include(a => a.Details)
                    .ThenInclude(d => d.Article)
                    .OrderByDescending(a => a.Date)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la récupération des approvisionnements : {ex.Message}");
                throw;
            }
        }

        public Approvisionnement GetById(int id)
        {
            try
            {
                return _context.Approvisionnements
                    .Include(a => a.Fournisseur)
                    .Include(a => a.Details)
                    .ThenInclude(d => d.Article)
                    .FirstOrDefault(a => a.Id == id) ?? throw new Exception("Approvisionnement non trouvé");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la récupération de l'approvisionnement : {ex.Message}");
                throw;
            }
        }

        public void Create(Approvisionnement approvisionnement)
        {
            try
            {
                foreach (var detail in approvisionnement.Details)
                {
                    detail.PrixUnitaire = detail.Article.PrixUnitaire;
                }

                _context.Approvisionnements.Add(approvisionnement);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la création de l'approvisionnement : {ex.Message}");
                throw;
            }
        }
    }
}
