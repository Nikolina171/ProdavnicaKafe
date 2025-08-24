using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProdavnicaKafe.Data;
using ProdavnicaKafe.Models.BO;
using System.Security.Claims;

namespace ProdavnicaKafe.Controllers
{
    [Authorize]
    public class RecenzijaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RecenzijaController(ApplicationDbContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var recenzije = await _context.Recenzije
                .Include(r => r.Proizvod)
                .OrderByDescending(r => r.Datum)
                .ToListAsync();

            return View(recenzije);
        }

        public async Task<IActionResult> Create(int proizvodId)
        {
            var korisnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var kupioProizvod = await _context.Porudzbine
                .Include(p => p.Stavke)
                .AnyAsync(p => p.KorisnikId == korisnikId &&
                               p.Stavke.Any(sp => sp.ProizvodID == proizvodId));

            if (!kupioProizvod)
                return Forbid();

            var postojiRecenzija = await _context.Recenzije
                .AnyAsync(r => r.KorisnikId == korisnikId && r.ProizvodID == proizvodId);

            if (postojiRecenzija)
                return RedirectToAction("Index");

            var proizvod = await _context.Proizvodi.FindAsync(proizvodId);
            if (proizvod == null)
                return NotFound();

            var recenzija = new RecenzijaBO
            {
                ProizvodID = proizvodId,
                Proizvod = proizvod

            };

            return View(recenzija);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(RecenzijaBO model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.KorisnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            model.Datum = DateTime.Now;

            Console.WriteLine($"Korisnik ID: {model.KorisnikId}");

            _context.Recenzije.Add(model);
            await _context.SaveChangesAsync();

            TempData["Poruka"] = "Hvala na recenziji!";
            return RedirectToAction("Index");
        }

    }
}
