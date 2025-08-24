using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProdavnicaKafe.Models;
using ProdavnicaKafe.Repositories;
using ProdavnicaKafe.Data;

namespace ProdavnicaKafe.Controllers
{

    public class HomeController : BaseController
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHomeRepository _homeRepository;
        private readonly ApplicationDbContext _context;
        public HomeController(
        ILogger<HomeController> logger,
        IHomeRepository homeRepository,
        IKorpaRepository korpaRepo, ApplicationDbContext context) : base(korpaRepo)
        {
            _logger = logger;
            _homeRepository = homeRepository;
            _context = context;
        }

        public async Task<IActionResult> Index(string searchTerm = "", int kategorijaID = 0, string sort = "")
        {
            var query = _context.Proizvodi.AsQueryable();

            if (kategorijaID > 0)
                query = query.Where(p => p.KategorijaID == kategorijaID);

            if (!string.IsNullOrEmpty(searchTerm))
                query = query.Where(p => p.Naziv != null && p.Naziv.Contains(searchTerm));

            query = sort switch
            {
                "asc" => query.OrderBy(p => p.Cena),
                "desc" => query.OrderByDescending(p => p.Cena),
                _ => query
            };

            var proizvodi = await query.ToListAsync();
            var kategorije = await _homeRepository.GetKategorije();

            var model = new ProizvodDisplayModel
            {
                Proizvodi = proizvodi,
                Kategorije = kategorije,
                SearchTerm = searchTerm,
                KategorijaID = kategorijaID
            };

            var aktivniKodovi = await _context.PromoKodovi
                .Where(k => k.Aktivan)
                .ToListAsync();

            ViewBag.AktivniKodovi = aktivniKodovi;
            ViewBag.Sort = sort;

            return View(model);
        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
