using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.ObjectModel;

namespace ProdavnicaKafe.Models.BO
{
    [Table("Porudzbina")]
    public class PorudzbinaBO
    {
        [Key]
        public int PorudzbinaID { get; set; }

        [Required]
        [ForeignKey("AspNetUsers")]
        [MaxLength(450)]
        public string? KorisnikId { get; set; }

        public DateTime Datum { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal UkupanIznos { get; set; }

        [ForeignKey("PromoKod")]
        public int? PromoKodID { get; set; }
        public PromoKodBO? PromoKod { get; set; }

        [Required]
        [MaxLength(30)]
        public string? Status { get; set; } = "Novo";

        [Required]
        [MaxLength(50)]
        public string? Ime { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Prezime { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Email { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Adresa { get; set; }

        [MaxLength(100)]
        public string? Napomena { get; set; }

        public virtual ICollection<StavkaPorudzbineBO> Stavke { get; set; } = new Collection<StavkaPorudzbineBO>();

    }
}