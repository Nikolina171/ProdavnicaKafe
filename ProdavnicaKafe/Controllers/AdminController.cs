using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProdavnicaKafe.Repositories;
using ProdavnicaKafe.Models.Admin;
using ProdavnicaKafe.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ProdavnicaKafe.Models.BO;

namespace ProdavnicaKafe.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IPorudzbinaRepository _porudzbinaRepo;
        private readonly ApplicationDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ApplicationDbContext _context;

        public AdminController(IPorudzbinaRepository porudzbinaRepo, ApplicationDbContext db, UserManager<IdentityUser> userManager, IWebHostEnvironment webHostEnvironment, ApplicationDbContext context)
        {
            _porudzbinaRepo = porudzbinaRepo;
            _db = db;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _context = context;
        }


        public IActionResult SvePorudzbine()
        {
            var model = new Dashboard
            {
                UkupnoPorudzbina = _db.Porudzbine.Count(),
                NovePorudzbine = _db.Porudzbine.Count(p => p.Status == "U obradi"),
                Porudzbine = _db.Porudzbine
                                .OrderByDescending(p => p.Datum)
                                .ToList()
            };

            return View(model);
        }

        public IActionResult DetaljiPorudzbine(int id)
        {
            var porudzbina = _db.Porudzbine
                                .Include(p => p.Stavke)
                                .ThenInclude(s => s.Proizvod)
                                .FirstOrDefault(p => p.PorudzbinaID == id);

            if (porudzbina == null)
            {
                return NotFound();
            }

            return View(porudzbina);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IzmeniStatus(int id, string noviStatus)
        {
            var porudzbina = _db.Porudzbine.FirstOrDefault(p => p.PorudzbinaID == id);
            if (porudzbina == null)
            {
                return NotFound();
            }

            porudzbina.Status = noviStatus;
            _db.SaveChanges();

            return RedirectToAction("DetaljiPorudzbine", new { id = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ObrisiPorudzbinu(int id)
        {
            var porudzbina = _db.Porudzbine
                                .Include(p => p.Stavke)
                                .FirstOrDefault(p => p.PorudzbinaID == id);

            if (porudzbina == null)
            {
                return NotFound();
            }

            _db.Porudzbine.Remove(porudzbina);
            _db.SaveChanges();

            TempData["Poruka"] = "Porudžbina je uspešno obrisana.";
            return RedirectToAction(nameof(SvePorudzbine));
        }

        public async Task<IActionResult> SviKorisnici()
        {
            var svi = await _userManager.Users.ToListAsync();
            var korisnici = new List<IdentityUser>();

            foreach (var u in svi)
            {
                var roles = await _userManager.GetRolesAsync(u);
                if (!roles.Contains("Admin"))
                    korisnici.Add(u);
            }

            return View(korisnici);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ObrisiKorisnika(string id)
        {
            var korisnik = await _userManager.FindByIdAsync(id);
            if (korisnik == null)
                return NotFound();

            await _userManager.DeleteAsync(korisnik);
            TempData["Poruka"] = "Korisnik uspešno obrisan.";

            return RedirectToAction(nameof(SviKorisnici));
        }

        public async Task<IActionResult> IzmeniKorisnika(string id)
        {
            var korisnik = await _userManager.FindByIdAsync(id);
            if (korisnik == null)
                return NotFound();

            return View(korisnik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IzmeniKorisnika(string id, IdentityUser model)
        {
            var korisnik = await _userManager.FindByIdAsync(id);
            if (korisnik == null)
                return NotFound();

            if (string.IsNullOrEmpty(model.Email))
            {
                ModelState.AddModelError("", "Email ne moze biti prazan.");
                return View(korisnik);
            }

            korisnik.Email = model.Email;
            korisnik.NormalizedEmail = model.Email.ToUpper();

            var rezultat = await _userManager.UpdateAsync(korisnik);

            if (rezultat.Succeeded)
            {
                TempData["Poruka"] = "Email korisnika uspešno izmenjen.";
                return RedirectToAction(nameof(SviKorisnici));
            }

            foreach (var error in rezultat.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(korisnik);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Proizvodi()
        {
            var model = _db.Proizvodi
                           .OrderBy(p => p.Naziv)
                           .ToList();
            return View(model);
        }      

        [HttpGet]
        public IActionResult KreirajProizvod()
        {
            ViewBag.Kategorije = _db.Kategorije.OrderBy(k => k.Naziv).ToList();
            ViewBag.Brendovi = _db.Brendovi.OrderBy(b => b.Naziv).ToList();

            return View(new ProizvodBO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KreirajProizvod(ProizvodBO proizvod)
        {
            if (!ModelState.IsValid)
            {
                await UcitajViewBagAsync();
                return View(proizvod);
            }

            try
            {
                if (proizvod.SlikaFajl != null && proizvod.SlikaFajl.Length > 0)
                {
                    string[] dozvoljeneEkstenzije = [".jpg", ".jpeg", ".png"];
                    string ekstenzija = Path.GetExtension(proizvod.SlikaFajl.FileName).ToLower();

                    if (!dozvoljeneEkstenzije.Contains(ekstenzija))
                        throw new InvalidOperationException("Dozvoljene su samo .jpg, .jpeg i .png slike.");

                    if (proizvod.SlikaFajl.Length > 1 * 1024 * 1024)
                        throw new InvalidOperationException("Slika ne sme biti veća od 1MB.");

                    string folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "slike");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string fileName = Guid.NewGuid().ToString() + ekstenzija;
                    string fullPath = Path.Combine(folderPath, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await proizvod.SlikaFajl.CopyToAsync(stream);
                    }

                    proizvod.SlikaUrl = "/slike/" + fileName;
                }

                _context.Proizvodi.Add(proizvod);
                await _context.SaveChangesAsync();

                
                return RedirectToAction("Proizvodi");
            }
            catch (InvalidOperationException ex)
            {
                TempData["errorMessage"] = ex.Message;
                await UcitajViewBagAsync();
                return View(proizvod);
            }
            catch (Exception)
            {
                TempData["errorMessage"] = "Došlo je do greške prilikom snimanja proizvoda.";
                await UcitajViewBagAsync();
                return View(proizvod);
            }
        }

        private async Task UcitajViewBagAsync()
        {
            ViewBag.Kategorije = await _context.Kategorije.ToListAsync();
            ViewBag.Brendovi = await _context.Brendovi.ToListAsync();
        }


        [Authorize(Roles = "Admin")]
        public IActionResult IzmeniProizvod(int id)
        {
            var proizvod = _db.Proizvodi.FirstOrDefault(p => p.ProizvodID == id);
            if (proizvod == null) return NotFound();

            ViewBag.Kategorije = _db.Kategorije.ToList();
            ViewBag.Brendovi = _db.Brendovi.ToList();

            var model = new ProizvodBO
            {
                ProizvodID = proizvod.ProizvodID,
                Naziv = proizvod.Naziv,
                Opis = proizvod.Opis,
                Cena = proizvod.Cena,
                KolicinaNaStanju = proizvod.KolicinaNaStanju,
                SlikaUrl = proizvod.SlikaUrl,
                KategorijaID = proizvod.KategorijaID,
                BrendID = proizvod.BrendID
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IzmeniProizvod(ProizvodBO model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Kategorije = _db.Kategorije.ToList();
                ViewBag.Brendovi = _db.Brendovi.ToList();
                return View(model);
            }

            var proizvod = _db.Proizvodi.FirstOrDefault(p => p.ProizvodID == model.ProizvodID);
            if (proizvod == null) return NotFound();

            proizvod.Naziv = model.Naziv;
            proizvod.Opis = model.Opis;
            proizvod.Cena = model.Cena;
            proizvod.KolicinaNaStanju = model.KolicinaNaStanju;
            proizvod.KategorijaID = model.KategorijaID;
            proizvod.BrendID = model.BrendID;

            if (model.SlikaFajl != null && model.SlikaFajl.Length > 0)
            {
                var allowedTypes = new[] { "image/jpeg", "image/png" };
                if (!allowedTypes.Contains(model.SlikaFajl.ContentType))
                {
                    TempData["errorMessage"] = "Dozvoljene su samo JPEG i PNG slike.";
                    ViewBag.Kategorije = _db.Kategorije.ToList();
                    ViewBag.Brendovi = _db.Brendovi.ToList();
                    return View(model);
                }

                if (model.SlikaFajl.Length > 1 * 1024 * 1024)
                {
                    TempData["errorMessage"] = "Slika ne sme biti veća od 1MB.";
                    ViewBag.Kategorije = _db.Kategorije.ToList();
                    ViewBag.Brendovi = _db.Brendovi.ToList();
                    return View(model);
                }

                var ekstenzija = Path.GetExtension(model.SlikaFajl.FileName);
                var nazivFajla = Guid.NewGuid().ToString() + ekstenzija;
                var putanja = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/slike", nazivFajla);

                using (var stream = new FileStream(putanja, FileMode.Create))
                {
                    await model.SlikaFajl.CopyToAsync(stream);
                }

                proizvod.SlikaUrl = nazivFajla;
            }

            _db.SaveChanges();
            TempData["Poruka"] = "Proizvod je uspešno izmenjen.";
            return RedirectToAction(nameof(Proizvodi));
        }



        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult ObrisiProizvod(int id)
        {
            var proizvod = _db.Proizvodi.FirstOrDefault(p => p.ProizvodID == id);
            if (proizvod == null) return NotFound();

            try
            {
                _db.Proizvodi.Remove(proizvod);
                _db.SaveChanges();
                TempData["Poruka"] = "Proizvod je uspešno obrisan.";
            }
            catch (DbUpdateException)
            {
                TempData["Greska"] = "Proizvod je povezan sa porudžbinama i ne može se obrisati.";
            }

            return RedirectToAction(nameof(Proizvodi));
        }

        [HttpGet]
        public IActionResult DodajKategoriju()
        {
            return View(new KategorijaBO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DodajKategoriju(KategorijaBO model)
        {
            if (!ModelState.IsValid) return View(model);

            var novaKategorija = new KategorijaBO { Naziv = model.Naziv };
            _context.Kategorije.Add(novaKategorija);
            await _context.SaveChangesAsync();

            TempData["Poruka"] = "Kategorija uspešno dodata.";
            return RedirectToAction("Proizvodi");
        }
        [HttpGet]
        public IActionResult DodajBrend()
        {
            return View(new BrendBO());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DodajBrend(BrendBO model)
        {
            if (!ModelState.IsValid) return View(model);

            var noviBrend = new BrendBO { Naziv = model.Naziv };
            _context.Brendovi.Add(noviBrend);
            await _context.SaveChangesAsync();

            TempData["Poruka"] = "Brend uspešno dodat.";
            return RedirectToAction("Proizvodi");
        }
        [Authorize(Roles = "Admin")]


        public async Task<IActionResult> NajprodavanijiProizvodi(int kategorijaId = 0, int brendId = 0)
        {
            var query = _context.StavkePorudzbine
            .Include(sp => sp.Proizvod)
            .ThenInclude(p => p.Kategorija)
            .Include(sp => sp.Proizvod.Brend)
            .AsQueryable();

            if (kategorijaId > 0)
                query = query.Where(sp => sp.Proizvod != null && sp.Proizvod.KategorijaID == kategorijaId);

            if (brendId > 0)
                query = query.Where(sp => sp.Proizvod != null && sp.Proizvod.BrendID == brendId);

            var podaci = await query
                .GroupBy(sp => sp.ProizvodID)
                .Select(g => new
                {
                    ProizvodID = g.Key,
                    Naziv = g.First().Proizvod != null ? g.First().Proizvod.Naziv : "Nepoznato",
                    UkupnaKolicina = g.Sum(x => x.Kolicina)
                })
                .OrderByDescending(x => x.UkupnaKolicina)
                .Take(10)
                .ToListAsync();


            ViewBag.Kategorije = await _context.Kategorije.ToListAsync();
            ViewBag.Brendovi = await _context.Brendovi.ToListAsync();
            ViewBag.KategorijaID = kategorijaId;
            ViewBag.BrendID = brendId;

            return View(podaci);
        }
    }

}