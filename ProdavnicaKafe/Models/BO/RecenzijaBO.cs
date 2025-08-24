using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProdavnicaKafe.Models.BO
{
    [Table("Recenzija")]
    public class RecenzijaBO
    {
        [Key]
        public int RecenzijaID { get; set; }

        [ForeignKey("AspNetUsers")]
        [MaxLength(450)]
        public string? KorisnikId { get; set; }

        [ForeignKey(nameof(Proizvod))]
        public int ProizvodID { get; set; }
        public ProizvodBO? Proizvod { get; set; }

        [Range(1, 5, ErrorMessage = "Ocena mora biti između 1 i 5.")]
        public int Ocena { get; set; }

        [MaxLength(1000)]
        public string? Komentar { get; set; }

        public DateTime Datum { get; set; }

    }
}
