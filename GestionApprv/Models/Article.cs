using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Article
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Libelle { get; set; }

        [Required]
        public decimal PrixUnitaire { get; set; }
    }
}
