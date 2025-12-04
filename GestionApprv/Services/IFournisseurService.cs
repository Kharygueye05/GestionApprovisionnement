using Models;

namespace Services
{
    public interface IFournisseurService
    {
        IEnumerable<Fournisseur> GetAllFournisseurs();
        Fournisseur GetById(int id);
    }
}
