using ProdavnicaKafe.Models.BO;
using ProdavnicaKafe.Models;

namespace ProdavnicaKafe.Repositories
{
    public interface IKorpaRepository
    {
        Task<int> DodajStavkuAsync(int proizvodId, int kolicina);
        Task<int> UkloniStavkuAsync(int proizvodId);
        Task<KorpaBO> DohvatiKorpuKorisnikaAsync();
        Task<int> BrojStavkiKorpeAsync();
        Task<bool> IzvrsiCheckoutAsync(CheckoutModel model);
        Task AzurirajKolicinuAsync(int proizvodId, int promena);
    }
}
