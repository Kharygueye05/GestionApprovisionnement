using System.ComponentModel.DataAnnotations;
namespace Models
{
    public class ApprovisionnementDetail
    {
        public int Id { get; set; }

        [Required]
        public int ApprovisionnementId { get; set; }
        public Approvisionnement Approvisionnement { get; set; }

        [Required]
        public int ArticleId { get; set; }
        public Article Article { get; set; }

        [Required]
        public int Quantite { get; set; }

        [Required]
        public decimal PrixUnitaire { get; set; }

        public decimal Montant => Quantite * PrixUnitaire;
    }
}
