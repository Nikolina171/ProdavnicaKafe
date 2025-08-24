using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProdavnicaKafe.Models.BO
{
    [Table("KorisceniPromoKodovi")]
    public class KorisceniPromoKodBO
    {
        [ForeignKey("AspNetUsers")]
        [MaxLength(450)]
        public string? KorisnikId { get; set; }

        [ForeignKey(nameof(PromoKod))]
        public int PromoKodID { get; set; }

        public DateTime DatumKoriscenja { get; set; }

        public PromoKodBO? PromoKod { get; set; }
    }
}
