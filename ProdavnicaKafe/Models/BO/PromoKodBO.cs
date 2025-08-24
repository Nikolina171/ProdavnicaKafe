using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProdavnicaKafe.Models.BO
{
    [Table("PromoKod")]
    public class PromoKodBO
    {
        [Key]
        public int PromoKodID { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Kod { get; set; }

        [Display(Name = "Procenat popusta")]
        [Range(0, 100)]
        public int PopustProcenat { get; set; }

        [Display(Name = "Datum isteka")]
        public DateTime DatumIsteka { get; set; }

        [Display(Name = "Minimalna vrednost")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal MinimalnaVrednost { get; set; }
        public bool Aktivan { get; set; }

        [ForeignKey("AspNetUsers")]
        [MaxLength(450)]
        public string? KreiraoKorisnikId { get; set; }

        public ICollection<KorisceniPromoKodBO>? KorisceniPromoKodovi { get; set; }

    }
}
