using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProdavnicaKafe.Models.BO
{
    [Table("Kategorija")]
    public class KategorijaBO
    {
        [Key]
        public int KategorijaID { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Naziv { get; set; }

        public ICollection<ProizvodBO>? Proizvodi { get; set; }
    }
}
