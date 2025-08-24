using System.ComponentModel.DataAnnotations;

namespace ProdavnicaKafe.Models.BO
{
    public class KorpaBO
    {
        [Key]
        public int KorpaID { get; set; }
        public string KorisnikId { get; set; } = null!;
        public ICollection<StavkaKorpeBO> Stavke { get; set; } = new List<StavkaKorpeBO>();
    }
}
