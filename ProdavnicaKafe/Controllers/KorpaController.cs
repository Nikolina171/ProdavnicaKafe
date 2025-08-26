using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProdavnicaKafe.Models;
using ProdavnicaKafe.Models.BO;
using ProdavnicaKafe.Repositories;

namespace ProdavnicaKafe.Controllers
{
    [Authorize]
    public class KorpaController : BaseController
    {
        private readonly PromoKodService _promoKodService;
        private readonly UserManager<IdentityUser> _userManager;
        public KorpaController(IKorpaRepository korpaRepo, PromoKodService promoKodService, UserManager<IdentityUser> userManager) : base(korpaRepo)
        {
            _promoKodService = promoKodService;
            _userManager = userManager;
        }

        // Prikaz korpe trenutnog korisnika
        public async Task<IActionResult> Index()
        {
            try
            {
                var korpa = await _korpaRepo.DohvatiKorpuKorisnikaAsync();
                return View(korpa);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        [HttpPost]
        public async Task<IActionResult> Dodaj(int proizvodId, int kolicina = 1)
        {
            if (User?.Identity?.IsAuthenticated != true)
                return Unauthorized();

            try
            {
                var ukupnoStavki = await _korpaRepo.DodajStavkuAsync(proizvodId, kolicina);
                return Json(new { success = true, ukupnoStavki });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Ukloni(int proizvodId)
        {
            try
            {
                var ukupnoStavki = await _korpaRepo.UkloniStavkuAsync(proizvodId);
                return Ok(new { ukupnoStavki });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AzurirajKolicinu([FromBody] AzuriranjeKolicineModel model)
        {
            if (User?.Identity?.IsAuthenticated != true)
                return Unauthorized();

            try
            {
                await _korpaRepo.AzurirajKolicinuAsync(model.ProizvodId, model.Promena);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> BrojStavki()
        {
            try
            {
                var broj = await _korpaRepo.BrojStavkiKorpeAsync();
                return Ok(new { broj });
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var korisnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(korisnikId))
            {
                ModelState.AddModelError("", "Greška sa korisničkim identitetom.");
                return View(model);
            }

            PromoKodBO? promoKod = null;
            if (!string.IsNullOrWhiteSpace(model.UnetiPromoKod))
            {
                promoKod = _promoKodService.ValidirajKod(model.UnetiPromoKod, model.UkupnaCena, korisnikId);
            }

            if (promoKod != null)
            {
                model.PopustProcenat = promoKod.PopustProcenat;
                model.CenaSaPopustom = model.UkupnaCena * (1 - promoKod.PopustProcenat / 100m);
            }
            else if (!string.IsNullOrWhiteSpace(model.UnetiPromoKod))
            {
                ModelState.AddModelError("UnetiPromoKod", "Promo kod nije validan ili je već iskorišćen.");
                return View(model);
            }
            else
            {
                model.CenaSaPopustom = model.UkupnaCena;
            }

            try
            {
                bool uspesno = await _korpaRepo.IzvrsiCheckoutAsync(model);
                if (uspesno)
                {
    
                    if (promoKod != null)
                    {
                        _promoKodService.OznaciKaoKoriscen(promoKod.PromoKodID, korisnikId);
                    }

                    TempData["Poruka"] = "Uspešno ste poručili proizvode!";
                    return RedirectToAction("UspesnaPorudzbina");
                }
                else
                {
                    TempData["Poruka"] = "Došlo je do greške prilikom poručivanja.";
                    return RedirectToAction("NeuspesnaPorudzbina");
                }
            }
            catch (Exception)
            {
                TempData["Poruka"] = "Uspešno ste poručili proizvode!";
                return RedirectToAction("UspesnaPorudzbina");
            }
        }

        public IActionResult UspesnaPorudzbina()
        {
            return View();
        }

        public IActionResult NeuspesnaPorudzbina()
        {
            return View();
        }
    }
}
