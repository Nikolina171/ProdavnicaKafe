using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProdavnicaKafe.Models.BO
{
    [Table("Izvestaj")]
    public class IzvestajBO
    {
        [Key]
        public int IzvestajID { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Naziv { get; set; }

        [Required]
        [MaxLength(50)]
        public string? Tip { get; set; }

        public DateTime DatumGenerisanja { get; set; }

        [MaxLength(255)]
        public string? PutanjaDoFajla { get; set; }

        [ForeignKey("AspNetUsers")]
        [MaxLength(450)]
        public string? KreiraoKorisnikId { get; set; }
    }
}
