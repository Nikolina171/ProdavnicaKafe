using ProdavnicaKafe.Data;
using ProdavnicaKafe.Models.BO;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

public class PromoKodService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<PromoKodService> _logger;

    public PromoKodService(ApplicationDbContext context, ILogger<PromoKodService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public PromoKodBO? ValidirajKod(string kod, decimal ukupnaCena, string korisnikId)
    {
        if (string.IsNullOrWhiteSpace(kod))
        {
            _logger.LogInformation("Kod je prazan");
            Debug.WriteLine("Kod je prazan");
            return null;
        }

        var promoKod = _context.PromoKodovi
            .Include(p => p.KorisceniPromoKodovi)
            .FirstOrDefault(p => p.Kod == kod && p.Aktivan);

        if (promoKod == null)
        {
            _logger.LogInformation($"Promo kod '{kod}' nije pronađen ili nije aktivan");
            Debug.WriteLine($"Promo kod '{kod}' nije pronađen ili nije aktivan");
            return null;
        }

        _logger.LogInformation($"Pronašao promo kod ID: {promoKod.PromoKodID}, Aktivan: {promoKod.Aktivan}");
        Debug.WriteLine($"Pronašao promo kod ID: {promoKod.PromoKodID}, Aktivan: {promoKod.Aktivan}");

        if (promoKod.DatumIsteka < DateTime.Now)
        {
            _logger.LogInformation($"Promo kod je istekao. Datum isteka: {promoKod.DatumIsteka}, Trenutno: {DateTime.Now}");
            Debug.WriteLine($"Promo kod je istekao. Datum isteka: {promoKod.DatumIsteka}, Trenutno: {DateTime.Now}");
            return null;
        }

        var korisceniKodovi = promoKod.KorisceniPromoKodovi?.Where(k => k.KorisnikId == korisnikId).ToList();
        _logger.LogInformation($"Pronađeno {korisceniKodovi?.Count ?? 0} korišćenih kodova za korisnika {korisnikId}");
        Debug.WriteLine($"Pronađeno {korisceniKodovi?.Count ?? 0} korišćenih kodova za korisnika {korisnikId}");

        if (promoKod.KorisceniPromoKodovi?.Any(k => k.KorisnikId == korisnikId) == true)
        {
            _logger.LogInformation("Kod je već korišćen od strane ovog korisnika");
            Debug.WriteLine("Kod je već korišćen od strane ovog korisnika");
            return null;
        }

        _logger.LogInformation("Kod je validan!");
        Debug.WriteLine("Kod je validan!");
        return promoKod;
    }

    public void OznaciKaoKoriscen(int promoKodId, string korisnikId)
    {
        var koriscen = new KorisceniPromoKodBO
        {
            PromoKodID = promoKodId,
            KorisnikId = korisnikId,
            DatumKoriscenja = DateTime.Now
        };
        _context.KorisceniPromoKodovi.Add(koriscen);
        _context.SaveChanges();

        _logger.LogInformation($"DEBUG: Označen kao korišćen - PromoKodID: {promoKodId}, KorisnikId: {korisnikId}");
        Debug.WriteLine($"DEBUG: Označen kao korišćen - PromoKodID: {promoKodId}, KorisnikId: {korisnikId}");
    }
}