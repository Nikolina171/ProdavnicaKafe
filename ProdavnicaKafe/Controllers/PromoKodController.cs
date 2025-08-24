using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProdavnicaKafe.Data;
using ProdavnicaKafe.Models.BO;

namespace ProdavnicaKafe.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PromoKodController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public PromoKodController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var promoKodovi = _context.PromoKodovi
                .OrderByDescending(p => p.DatumIsteka)
                .ToList();

            return View(promoKodovi);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new PromoKodBO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PromoKodBO model)
        {
            if (!ModelState.IsValid) return View(model);

            if (_context.PromoKodovi.Any(p => p.Kod == model.Kod))
            {
                ModelState.AddModelError("Kod", "Promo kod već postoji.");
                return View(model);
            }

            model.KreiraoKorisnikId = _userManager.GetUserId(User);
            _context.PromoKodovi.Add(model);
            await _context.SaveChangesAsync();

            TempData["Poruka"] = "Promo kod uspešno kreiran.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deaktiviraj(int id)
        {
            var kod = await _context.PromoKodovi.FindAsync(id);
            if (kod == null)
            {
                return NotFound();
            }

            kod.Aktivan = false;
            await _context.SaveChangesAsync();

            TempData["Poruka"] = $"Promo kod '{kod.Kod}' je deaktiviran.";
            return RedirectToAction("Proizvodi", "Admin");
        }

    }
}
