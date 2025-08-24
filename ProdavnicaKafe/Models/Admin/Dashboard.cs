using ProdavnicaKafe.Models.BO;

namespace ProdavnicaKafe.Models.Admin
{
    public class Dashboard
    {
        public int UkupnoPorudzbina { get; set; }
        public int NovePorudzbine { get; set; }
        public List<PorudzbinaBO> Porudzbine { get; set; } = new List<PorudzbinaBO>();
    }
}
