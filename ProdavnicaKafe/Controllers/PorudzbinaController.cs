using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProdavnicaKafe.Repositories;
using System.Security.Claims;

namespace ProdavnicaKafe.Controllers
{
    [Authorize]
    public class PorudzbinaController : Controller
    {
        private readonly IPorudzbinaRepository _repo;
        

        public PorudzbinaController(IPorudzbinaRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Porudzbina()
        {
            var korisnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(korisnikId))
            {
                TempData["Poruka"] = "Došlo je do greške sa korisničkim identitetom.";
                return RedirectToAction("Index", "Home");
            }

            var porudzbine = await _repo.VratiPorudzbineZaKorisnikaAsync(korisnikId);
            return View("~/Views/Korisnik/Porudzbina.cshtml", porudzbine);
        }
    }
}
