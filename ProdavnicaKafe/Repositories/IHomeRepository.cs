using ProdavnicaKafe.Models.BO;

namespace ProdavnicaKafe.Repositories
{
    public interface IHomeRepository
    {
        Task<IEnumerable<KategorijaBO>> GetKategorije();
        Task<IEnumerable<ProizvodBO>> GetProizvodi(string naziv = "", int kategorijaId = 0);


    }
}
