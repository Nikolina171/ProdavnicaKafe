using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProdavnicaKafe.Models.BO
{
    [Table("StavkePorudzbine")]
    public class StavkaPorudzbineBO
    {
        [Key]
        public int StavkaID { get; set; }

        [ForeignKey(nameof(Porudzbina))]
        public int PorudzbinaID { get; set; }
        public PorudzbinaBO? Porudzbina { get; set; }

        [ForeignKey(nameof(Proizvod))]
        public int ProizvodID { get; set; }
        public ProizvodBO? Proizvod { get; set; }

        public int Kolicina { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Cena { get; set; }

    }
}
