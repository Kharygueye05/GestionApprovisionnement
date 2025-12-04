using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Approvisionnement
    {
        public int Id { get; set; }
        
        [Required]
        public string Reference { get; set; }
        
        [Required]
        public DateTime Date { get; set; } = DateTime.Now;
        
        [Required]
        public int FournisseurId { get; set; }
        public Fournisseur Fournisseur { get; set; }
        
        public string Observation { get; set; }
        public string Statut { get; set; } = "En attente";

        public List<ApprovisionnementDetail> Details { get; set; } = new();
    }
}
