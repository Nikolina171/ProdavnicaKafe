using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ProdavnicaKafe.Repositories;

namespace ProdavnicaKafe.Controllers
{
    public class BaseController : Controller
    {
        protected readonly IKorpaRepository _korpaRepo;

        public BaseController(IKorpaRepository korpaRepo)
        {
            _korpaRepo = korpaRepo;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var korisnikId = User?.Identity != null && User.Identity.IsAuthenticated ? User.Identity.Name : null;

            if (korisnikId != null)
            {
                var korpa = await _korpaRepo.DohvatiKorpuKorisnikaAsync();
                ViewBag.BrojStavkiUKorpi = korpa?.Stavke?.Sum(s => s.Kolicina) ?? 0;
            }
            else
            {
                ViewBag.BrojStavkiUKorpi = 0;
            }

            await next();
        }

    }
}
