using Microsoft.EntityFrameworkCore;
using ProdavnicaKafe.Data;
using ProdavnicaKafe.Models.BO;

namespace ProdavnicaKafe.Repositories
{
    public class HomeRepository : IHomeRepository
    {
        private readonly ApplicationDbContext _context;

        public HomeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProizvodBO>> GetProizvodi(string searchTerm = "", int kategorijaId = 0)
        {
            var query = _context.Proizvodi.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(p => (p.Naziv ?? "").ToLower().Contains(searchTerm.ToLower()));

            if (kategorijaId > 0)
                query = query.Where(p => p.KategorijaID == kategorijaId);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<KategorijaBO>> GetKategorije()
        {
            return await _context.Kategorije.ToListAsync();
        }

    }
}
