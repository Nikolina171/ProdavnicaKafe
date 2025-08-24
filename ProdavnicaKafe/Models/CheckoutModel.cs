using System.ComponentModel.DataAnnotations;

namespace ProdavnicaKafe.Models
{
    public class CheckoutModel
    {
        [Required(ErrorMessage = "Ime je obavezno")]
        public string? Ime { get; set; }

        [Required(ErrorMessage = "Prezime je obavezno")]
        public string? Prezime { get; set; }

        [Required(ErrorMessage = "Email je obavezan")]
        [EmailAddress(ErrorMessage = "Neispravan email format")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Telefon je obavezan")]
        public string? Telefon { get; set; }

        [Required(ErrorMessage = "Adresa je obavezna")]
        public string? Adresa { get; set; }

        public string? Napomena { get; set; }
        public string? UnetiPromoKod { get; set; }
        public decimal UkupnaCena { get; set; }
        public decimal CenaSaPopustom { get; set; }
        public int PopustProcenat { get; set; }

    }
}
