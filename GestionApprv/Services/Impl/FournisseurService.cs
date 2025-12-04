using Data;
using Models;

namespace Services
{
    public class FournisseurService : IFournisseurService
    {
        private readonly GesApprvDbContext _context;
        private readonly ILogger<FournisseurService> _logger;

        public FournisseurService(GesApprvDbContext context, ILogger<FournisseurService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Fournisseur> GetAllFournisseurs()
        {
            try
            {
                return _context.Fournisseurs.OrderBy(f => f.Nom).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la récupération des fournisseurs : {ex.Message}");
                throw;
            }
        }

        public Fournisseur GetById(int id)
        {
            try
            {
                return _context.Fournisseurs.FirstOrDefault(f => f.Id == id) 
                       ?? throw new Exception("Fournisseur non trouvé");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Erreur lors de la récupération du fournisseur : {ex.Message}");
                throw;
            }
        }
    }
}
