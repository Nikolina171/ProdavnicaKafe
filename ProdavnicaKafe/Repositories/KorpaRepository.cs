using ProdavnicaKafe.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProdavnicaKafe.Models.BO;
using ProdavnicaKafe.Models;

namespace ProdavnicaKafe.Repositories
{
    public class KorpaRepository : IKorpaRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public KorpaRepository(ApplicationDbContext db, IHttpContextAccessor httpContextAccessor, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        private string? GetKorisnikId()
        {
            var principal = _httpContextAccessor.HttpContext?.User;
            if (principal == null || !principal.Identity?.IsAuthenticated == true)
            {
                Console.WriteLine("Korisnik nije prijavljen (null principal)");
                return null;
            }

            return _userManager.GetUserId(principal);
        }

        public async Task<int> DodajStavkuAsync(int proizvodId, int kolicina)
        {
            var korisnikId = GetKorisnikId();
            if (korisnikId == null)
                throw new UnauthorizedAccessException("Korisnik nije prijavljen");

            var korpa = await _db.Korpe.FirstOrDefaultAsync(k => k.KorisnikId == korisnikId);
            if (korpa == null)
            {
                korpa = new KorpaBO { KorisnikId = korisnikId };
                _db.Korpe.Add(korpa);
                await _db.SaveChangesAsync();
            }

            var stavka = await _db.StavkeKorpe
                .FirstOrDefaultAsync(s => s.KorpaID == korpa.KorpaID && s.ProizvodID == proizvodId);

            if (stavka != null)
            {
                stavka.Kolicina += kolicina;
            }
            else
            {
                var proizvod = await _db.Proizvodi.FindAsync(proizvodId);
                if (proizvod == null)
                    throw new Exception("Proizvod ne postoji");

                stavka = new StavkaKorpeBO
                {
                    ProizvodID = proizvodId,
                    KorpaID = korpa.KorpaID,
                    Kolicina = kolicina,
                    Cena = proizvod.Cena
                };
                _db.StavkeKorpe.Add(stavka);
            }

            await _db.SaveChangesAsync();
            return await UkupnoStavki(korisnikId);
        }

        public async Task AzurirajKolicinuAsync(int proizvodId, int promena)
        {
            var korisnikId = GetKorisnikId();
            if (korisnikId == null)
                throw new UnauthorizedAccessException("Korisnik nije prijavljen");

            var korpa = await _db.Korpe
                .Include(k => k.Stavke)
                .ThenInclude(s => s.Proizvod)
                .FirstOrDefaultAsync(k => k.KorisnikId == korisnikId);

            if (korpa == null)
                throw new Exception("Korpa nije pronađena.");

            var stavka = korpa.Stavke.FirstOrDefault(s => s.Proizvod.ProizvodID == proizvodId);
            if (stavka == null)
                throw new Exception("Proizvod nije u korpi.");

            stavka.Kolicina += promena;

            if (stavka.Kolicina <= 0)
            {
                korpa.Stavke.Remove(stavka);
            }

            await _db.SaveChangesAsync();
        }

        public async Task<int> UkloniStavkuAsync(int proizvodId)
        {
            var korisnikId = GetKorisnikId();
            if (korisnikId == null)
                throw new UnauthorizedAccessException("Korisnik nije prijavljen");

            var korpa = await _db.Korpe.FirstOrDefaultAsync(k => k.KorisnikId == korisnikId);
            if (korpa == null)
                throw new Exception("Korpa ne postoji");

            var stavka = await _db.StavkeKorpe
                .FirstOrDefaultAsync(s => s.KorpaID == korpa.KorpaID && s.ProizvodID == proizvodId);

            if (stavka == null)
                throw new Exception("Stavka nije pronađena u korpi");

            if (stavka.Kolicina > 1)
                stavka.Kolicina--;
            else
                _db.StavkeKorpe.Remove(stavka);

            await _db.SaveChangesAsync();
            return await UkupnoStavki(korisnikId);
        }

        public async Task<KorpaBO> DohvatiKorpuKorisnikaAsync()
        {
            var korisnikId = GetKorisnikId();
            if (korisnikId == null)
                throw new UnauthorizedAccessException("Korisnik nije prijavljen");

            var korpa = await _db.Korpe
                .Include(k => k.Stavke)
                .ThenInclude(s => s.Proizvod)
                .FirstOrDefaultAsync(k => k.KorisnikId == korisnikId);

            return korpa ?? new KorpaBO { KorisnikId = korisnikId, Stavke = new List<StavkaKorpeBO>() };
        }

        public async Task<int> BrojStavkiKorpeAsync()
        {
            var korisnikId = GetKorisnikId();
            if (korisnikId == null)
                return 0;

            return await (from k in _db.Korpe
                          join s in _db.StavkeKorpe on k.KorpaID equals s.KorpaID
                          where k.KorisnikId == korisnikId
                          select s.Kolicina).SumAsync();
        }

        public async Task<bool> IzvrsiCheckoutAsync(CheckoutModel model)
        {
            var korisnikId = GetKorisnikId();
            if (korisnikId == null)
                throw new UnauthorizedAccessException("Korisnik nije prijavljen");

            var korpa = await _db.Korpe
                .Include(k => k.Stavke)
                .ThenInclude(s => s.Proizvod)
                .FirstOrDefaultAsync(k => k.KorisnikId == korisnikId);

            if (korpa == null || !korpa.Stavke.Any())
                throw new Exception("Korpa je prazna");

            using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                decimal ukupno = korpa.Stavke.Sum(s => s.Cena * s.Kolicina);
                PromoKodBO? promo = null;

                if (!string.IsNullOrEmpty(model.UnetiPromoKod))
                {
                    promo = await _db.PromoKodovi
                        .FirstOrDefaultAsync(p => p.Kod == model.UnetiPromoKod);

                    if (promo == null)
                        throw new Exception("Promo kod ne postoji");

                    if (!promo.Aktivan || promo.DatumIsteka < DateTime.Now)
                        throw new Exception("Promo kod nije aktivan ili je istekao");

                    if (ukupno < promo.MinimalnaVrednost)
                        throw new Exception($"Promo kod važi samo za minimalnu vrednost {promo.MinimalnaVrednost}");

                    bool vecKoriscen = await _db.KorisceniPromoKodovi
                        .AnyAsync(k => k.KorisnikId == korisnikId && k.PromoKodID == promo.PromoKodID);

                    if (vecKoriscen)
                        throw new Exception("Već ste koristili ovaj promo kod");


                    ukupno -= ukupno * (promo.PopustProcenat / 100m);
                    if (ukupno < 0) ukupno = 0;
                }

                // Kreiranje porudžbine
                var porudzbina = new PorudzbinaBO
                {
                    KorisnikId = korisnikId,
                    Datum = DateTime.Now,
                    UkupanIznos = ukupno,
                    Status = "U obradi",
                    Ime = model.Ime,
                    Prezime = model.Prezime,
                    Email = model.Email,
                    Adresa = model.Adresa,
                    Napomena = model.Napomena,
                    PromoKodID = promo?.PromoKodID
                };
                _db.Porudzbine.Add(porudzbina);
                await _db.SaveChangesAsync();

                // Stavke porudžbine i ažuriranje zaliha
                foreach (var stavkaKorpe in korpa.Stavke)
                {
                    var stavkaPorudzbine = new StavkaPorudzbineBO
                    {
                        PorudzbinaID = porudzbina.PorudzbinaID,
                        ProizvodID = stavkaKorpe.ProizvodID,
                        Kolicina = stavkaKorpe.Kolicina,
                        Cena = stavkaKorpe.Cena
                    };
                    _db.StavkePorudzbine.Add(stavkaPorudzbine);

                    var proizvod = await _db.Proizvodi.FindAsync(stavkaKorpe.ProizvodID);
                    if (proizvod == null)
                        throw new Exception("Proizvod ne postoji");

                    if (proizvod.KolicinaNaStanju < stavkaKorpe.Kolicina)
                        throw new Exception($"Nema dovoljno proizvoda {proizvod.Naziv} na stanju.");

                    proizvod.KolicinaNaStanju -= stavkaKorpe.Kolicina;
                }

                // Zabeleži korišćenje promo koda
                if (promo != null)
                {
                    var koriscenKod = new KorisceniPromoKodBO
                    {
                        KorisnikId = korisnikId,
                        PromoKodID = promo.PromoKodID,
                        DatumKoriscenja = DateTime.Now
                    };
                    _db.KorisceniPromoKodovi.Add(koriscenKod);
                }

                await _db.SaveChangesAsync();
                _db.StavkeKorpe.RemoveRange(korpa.Stavke);
                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine($"Greška pri checkout-u: {ex.Message}");
                throw;
            }
        }


        private async Task<int> UkupnoStavki(string korisnikId)
        {
            if (string.IsNullOrEmpty(korisnikId)) return 0;

            return await (from k in _db.Korpe
                          join s in _db.StavkeKorpe on k.KorpaID equals s.KorpaID
                          where k.KorisnikId == korisnikId
                          select s.Kolicina).SumAsync();
        }
    }
}