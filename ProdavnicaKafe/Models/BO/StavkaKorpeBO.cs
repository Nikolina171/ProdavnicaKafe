using System.ComponentModel.DataAnnotations;
using ProdavnicaKafe.Models.BO;


namespace ProdavnicaKafe.Models.BO
{
    public class StavkaKorpeBO
    {
        [Key]
        public int StavkaID { get; set; }
        public int KorpaID { get; set; }
        public KorpaBO Korpa { get; set; } = null!;
        public int ProizvodID { get; set; }
        public ProizvodBO Proizvod { get; set; } = null!;
        public int Kolicina { get; set; }
        public decimal Cena { get; set; }
    }
}
