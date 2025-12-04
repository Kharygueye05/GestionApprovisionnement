using System.ComponentModel.DataAnnotations;

namespace Models
{
    public class Fournisseur
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Le nom du fournisseur est obligatoire")]
        [StringLength(100)]
        public string Nom { get; set; }
        
        [StringLength(20)]
        public string Telephone { get; set; }
        
        [StringLength(200)]
        public string Adresse { get; set; }
    }
}
