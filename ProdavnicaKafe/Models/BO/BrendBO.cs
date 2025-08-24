using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProdavnicaKafe.Models.BO
{
    [Table("Brend")]
    public class BrendBO
    {
        [Key]
        public int BrendID { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Naziv { get; set; }

        public ICollection<ProizvodBO>? Proizvodi { get; set; }
    }
}
