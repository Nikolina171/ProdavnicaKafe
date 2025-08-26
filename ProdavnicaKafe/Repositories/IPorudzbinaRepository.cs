using ProdavnicaKafe.Models.BO;
using ProdavnicaKafe.Models;


namespace ProdavnicaKafe.Repositories
{
    public interface IPorudzbinaRepository
    {
        Task<List<PorudzbinaBO>> VratiPorudzbineZaKorisnikaAsync(string korisnikId);


    }
}
