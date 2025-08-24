using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProdavnicaKafe.Models.BO
{
    [Table("Proizvod")]
    public class ProizvodBO
    {
        [Key]
        public int ProizvodID { get; set; }

        [Required(ErrorMessage = "Naziv je obavezan.")]
        [MaxLength(100)]
        public string? Naziv { get; set; }

        [Required(ErrorMessage = "Opis je obavezan.")]
        public string? Opis { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Required(ErrorMessage = "Cena je obavezna.")]
        public decimal Cena { get; set; }

        [Required(ErrorMessage = "Količina na stanju je obavezna.")]
        public int KolicinaNaStanju { get; set; }

        [MaxLength(255)]
        public string? SlikaUrl { get; set; }

        [NotMapped]
        public IFormFile? SlikaFajl { get; set; }

        [ForeignKey(nameof(Kategorija))]
        public int KategorijaID { get; set; }
        public KategorijaBO? Kategorija { get; set; }

        [ForeignKey(nameof(Brend))]
        public int BrendID { get; set; }
        public BrendBO? Brend { get; set; }

        public DateTime DatumKreiranja { get; set; } = DateTime.Now;

        public ICollection<RecenzijaBO>? Recenzije { get; set; }
        public ICollection<StavkaPorudzbineBO>? StavkePorudzbine { get; set; }
    }
}
