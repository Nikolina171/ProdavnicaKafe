using Microsoft.EntityFrameworkCore;
using ProdavnicaKafe.Data;
using ProdavnicaKafe.Models.BO;

namespace ProdavnicaKafe.Repositories
{
    public class PorudzbinaRepository : IPorudzbinaRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PorudzbinaRepository(ApplicationDbContext db, IHttpContextAccessor httpContextAccessor)
        {
            _db = db;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<PorudzbinaBO>> VratiPorudzbineZaKorisnikaAsync(string korisnikId)
        {
            return await _db.Porudzbine
                .Include(p => p.Stavke)
                    .ThenInclude(s => s.Proizvod)
                .Where(p => p.KorisnikId == korisnikId)
                .OrderByDescending(p => p.Datum)
                .ToListAsync();
        }


    }
}