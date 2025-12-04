using Models;

namespace Services
{
    public interface IApprovisionnementService
    {
        IEnumerable<Approvisionnement> GetAllApprovisionnements();
        Approvisionnement GetById(int id);
        void Create(Approvisionnement approvisionnement);
    }
}
