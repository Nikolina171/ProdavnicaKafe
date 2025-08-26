using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProdavnicaKafe.Constants;
using ProdavnicaKafe.Models.BO;

namespace ProdavnicaKafe.Data
{
    public class DbSeeder
    {
        public static async Task SeedDefaultData(IServiceProvider service)
        {
            try
            {
                var context = service.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;
                var userMgr = service.GetService(typeof(UserManager<IdentityUser>)) as UserManager<IdentityUser>;
                var roleMgr = service.GetService(typeof(RoleManager<IdentityRole>)) as RoleManager<IdentityRole>;

                if (context == null || userMgr == null || roleMgr == null)
                    throw new Exception("Nisu pronađeni potrebni servisi.");

                if ((await context.Database.GetPendingMigrationsAsync()).Any())
                {
                    await context.Database.MigrateAsync();
                }

                // Role
                if (!await roleMgr.RoleExistsAsync(Roles.Admin))
                    await roleMgr.CreateAsync(new IdentityRole(Roles.Admin));

                if (!await roleMgr.RoleExistsAsync(Roles.Korisnik))
                    await roleMgr.CreateAsync(new IdentityRole(Roles.Korisnik));

                // Admin
                var adminEmail = "admin@kafa.com";
                var adminUser = await userMgr.FindByEmailAsync(adminEmail);

                if (adminUser == null)
                {
                    adminUser = new IdentityUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true
                    };

                    var result = await userMgr.CreateAsync(adminUser, "Admin@123");
                    if (result.Succeeded)
                    {
                        await userMgr.AddToRoleAsync(adminUser, Roles.Admin);
                    }
                    else
                    {
                        throw new Exception("Neuspešno kreiranje admin korisnika: " + string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }

                // Korisnici
                var korisnici = new List<(string Email, string Password)>
                {
                    ("vukasin@gmail.com", "Vukasin@123"),
                    ("nina@gmail.com", "Nina@123"),
                    ("nikolina@gmail.com", "Nikolina@123"),
                    ("ivana@gmail.com", "Ivana@123")
                };

                foreach (var (email, password) in korisnici)
                {
                    var existingUser = await userMgr.FindByEmailAsync(email);
                    if (existingUser == null)
                    {
                        var newUser = new IdentityUser
                        {
                            Email = email,
                            EmailConfirmed = true
                        };

                        newUser.UserName = email;

                        var result = await userMgr.CreateAsync(newUser, password);
                        if (result.Succeeded)
                        {
                            await userMgr.AddToRoleAsync(newUser, Roles.Korisnik);
                        }
                        else
                        {
                            Console.WriteLine($"Greška pri kreiranju korisnika {email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                        }
                    }
                }

                // Brend
                if (!context.Brendovi.Any())
                {
                    var brendovi = new List<BrendBO>
                    {
                        new BrendBO { Naziv = "Lavazza" },
                        new BrendBO { Naziv = "Illy" },
                        new BrendBO { Naziv = "Nescafe" },
                        new BrendBO { Naziv = "Julius Meinl" },
                        new BrendBO { Naziv = "Starbucks" }
                    };

                    context.Brendovi.AddRange(brendovi);
                    await context.SaveChangesAsync();
                }

                // Kategorije
                if (!context.Kategorije.Any())
                {
                    var kategorije = new List<KategorijaBO>
                    {
                        new KategorijaBO { Naziv = "Espresso" },
                        new KategorijaBO { Naziv = "Instant" },
                        new KategorijaBO { Naziv = "Bez kofeina" },
                        new KategorijaBO { Naziv = "Blend" },
                        new KategorijaBO { Naziv = "Kapsule" }
                    };

                    context.Kategorije.AddRange(kategorije);
                    await context.SaveChangesAsync();
                }

                // Proizvodi
                if (!context.Proizvodi.Any())
                {
                    var lavazza = context.Brendovi.First(b => b.Naziv == "Lavazza");
                    var illy = context.Brendovi.First(b => b.Naziv == "Illy");
                    var nescafe = context.Brendovi.First(b => b.Naziv == "Nescafe");
                    var juliusMeinl = context.Brendovi.First(b => b.Naziv == "Julius Meinl");
                    var starbucks = context.Brendovi.First(b => b.Naziv == "Starbucks");

                    var espresso = context.Kategorije.First(k => k.Naziv == "Espresso");
                    var instant = context.Kategorije.First(k => k.Naziv == "Instant");
                    var bezKofeina = context.Kategorije.First(k => k.Naziv == "Bez kofeina");
                    var blend = context.Kategorije.First(k => k.Naziv == "Blend");
                    var kapsule = context.Kategorije.First(k => k.Naziv == "Kapsule");

                    var proizvodi = new List<ProizvodBO>
                    {
                        new ProizvodBO
                        {
                            Naziv = "Lavazza Crema e Gusto",
                            Opis = "Intenzivna i aromatična mlevena kafa",
                            Cena = 799,
                            KolicinaNaStanju = 50,
                            KategorijaID = blend.KategorijaID,
                            BrendID = lavazza.BrendID,
                            SlikaUrl = "/slike/blend.png",
                            DatumKreiranja = DateTime.Now
                        },
                        new ProizvodBO
                        {
                            Naziv = "Illy Espresso Zrno",
                            Opis = "100% Arabika za savršeni espresso",
                            Cena = 1299,
                            KolicinaNaStanju = 30,
                            KategorijaID = espresso.KategorijaID,
                            BrendID = illy.BrendID,
                            SlikaUrl = "/slike/espresso.png",
                            DatumKreiranja = DateTime.Now
                        },
                        new ProizvodBO
                        {
                            Naziv = "Nescafe Classic",
                            Opis = "Klasicna instant kafa",
                            Cena = 599,
                            KolicinaNaStanju = 15,
                            KategorijaID = instant.KategorijaID,
                            BrendID = nescafe.BrendID,
                            SlikaUrl = "/slike/instant.png",
                            DatumKreiranja = DateTime.Now
                        },
                        new ProizvodBO
                        {
                            Naziv = "Julius Meinl Caps - Espresso",
                            Opis = "Kapsule za espresso kafu",
                            Cena = 1099,
                            KolicinaNaStanju = 5,
                            KategorijaID = kapsule.KategorijaID,
                            BrendID = juliusMeinl.BrendID,
                            SlikaUrl = "/slike/kapsule.png",
                            DatumKreiranja = DateTime.Now
                        },
                        new ProizvodBO
                        {
                            Naziv = "Starbucks Decaf House Blend",
                            Opis = "Bez kofeina, punog ukusa",
                            Cena = 1399,
                            KolicinaNaStanju = 3,
                            KategorijaID = bezKofeina.KategorijaID,
                            BrendID = starbucks.BrendID,
                            SlikaUrl = "/slike/decaf.png",
                            DatumKreiranja = DateTime.Now
                        },
                        new ProizvodBO
                        {
                            Naziv = "Starbucks Pike Place Roast",
                            Opis = "Blaga i izbalansirana kafa sa notama čokolade",
                            Cena = 850,
                            KolicinaNaStanju = 10,
                            KategorijaID = blend.KategorijaID,
                            BrendID = starbucks.BrendID,
                            SlikaUrl = "/slike/blend.png",
                            DatumKreiranja = DateTime.Now
                        },
                        new ProizvodBO
                        {
                            Naziv = "Lavazza Espresso Point",
                            Opis = "Kapsule sa klasičnim espresso ukusom",
                            Cena = 1400,
                            KolicinaNaStanju = 35,
                            KategorijaID = kapsule.KategorijaID,
                            BrendID = lavazza.BrendID,
                            SlikaUrl = "/slike/kapsule.png",
                            DatumKreiranja = DateTime.Now
                        }
                    };

                    context.Proizvodi.AddRange(proizvodi);
                    await context.SaveChangesAsync();
                }

                // PromoKod
                if (!context.PromoKodovi.Any())
                {
                    var admin = await userMgr.FindByEmailAsync("admin@kafa.com");

                    var promoKodovi = new List<PromoKodBO>
                    {
                        new PromoKodBO
                        {
                            Kod = "KAFA",
                            PopustProcenat = 20,
                            DatumIsteka = DateTime.Now.AddDays(15),
                            MinimalnaVrednost = 200,
                            Aktivan = true,
                            KreiraoKorisnikId = admin?.Id
                        }
                    };

                    context.PromoKodovi.AddRange(promoKodovi);
                    await context.SaveChangesAsync();
                }

                // Porudzbine i Stavke
                if (!context.Porudzbine.Any())
                {
                    var korisnik1 = await userMgr.FindByEmailAsync("vukasin@gmail.com");
                    var korisnik2 = await userMgr.FindByEmailAsync("nina@gmail.com");

                    var starbucksDecaf = context.Proizvodi.First(p => p.Naziv == "Starbucks Decaf House Blend");
                    var lavazzaCrema = context.Proizvodi.First(p => p.Naziv == "Lavazza Crema e Gusto");
                    var illyEspresso = context.Proizvodi.First(p => p.Naziv == "Illy Espresso Zrno");

                    var porudzbine = new List<PorudzbinaBO>
                    {
                        new PorudzbinaBO
                        {
                            KorisnikId = korisnik1?.Id,
                            Datum = DateTime.Now.AddDays(-3),
                            UkupanIznos = 1399,
                            Status = "Završeno",
                            Ime = "Vukašin",
                            Prezime = "Petrović",
                            Email = korisnik1?.Email,
                            Adresa = "Glavna 12",
                            Napomena = "Bez kofeina"
                        },
                        new PorudzbinaBO
                        {
                            KorisnikId = korisnik2?.Id,
                            Datum = DateTime.Now.AddDays(-1),
                            UkupanIznos = 799 + (1299 * 2),
                            Status = "Završeno",
                            Ime = "Nikolina",
                            Prezime = "Sviračević",
                            Email = korisnik2?.Email,
                            Adresa = "Ulica 5",
                            Napomena = "Dostava pre podne"
                        }
                    };

                    context.Porudzbine.AddRange(porudzbine);
                    await context.SaveChangesAsync();

                    var porudzbina1 = porudzbine[0];
                    var porudzbina2 = porudzbine[1];

                    var stavke = new List<StavkaPorudzbineBO>
                    {
                        new StavkaPorudzbineBO
                        {
                            PorudzbinaID = porudzbina1.PorudzbinaID,
                            ProizvodID = starbucksDecaf.ProizvodID,
                            Kolicina = 1,
                            Cena = 1399
                        },
                        new StavkaPorudzbineBO
                        {
                            PorudzbinaID = porudzbina2.PorudzbinaID,
                            ProizvodID = lavazzaCrema.ProizvodID,
                            Kolicina = 1,
                            Cena = 799
                        },
                        new StavkaPorudzbineBO
                        {
                            PorudzbinaID = porudzbina2.PorudzbinaID,
                            ProizvodID = illyEspresso.ProizvodID,
                            Kolicina = 2,
                            Cena = 1299
                        }
                    };

                    context.StavkePorudzbine.AddRange(stavke);
                    await context.SaveChangesAsync();
                }

                // Recenzije
                if (!context.Recenzije.Any())
                {
                    var korisnik1 = await userMgr.FindByEmailAsync("nikolina@gmail.com");
                    var korisnik2 = await userMgr.FindByEmailAsync("nina@gmail.com");

                    var lavazzaCrema = context.Proizvodi.First(p => p.Naziv == "Lavazza Crema e Gusto");
                    var illyEspresso = context.Proizvodi.First(p => p.Naziv == "Illy Espresso Zrno");
                    var nescafeClassic = context.Proizvodi.First(p => p.Naziv == "Nescafe Classic");
                    var starbucksDecaf = context.Proizvodi.First(p => p.Naziv == "Starbucks Decaf House Blend");

                    var recenzije = new List<RecenzijaBO>
                    {
                        new RecenzijaBO
                        {
                            KorisnikId = korisnik1?.Id,
                            ProizvodID = lavazzaCrema.ProizvodID,
                            Ocena = 5,
                            Komentar = "Savršena aroma, idealna za jutarnju kafu!",
                            Datum = DateTime.Now.AddDays(-5)
                        },
                        new RecenzijaBO
                        {
                            KorisnikId = korisnik2?.Id,
                            ProizvodID = lavazzaCrema.ProizvodID,
                            Ocena = 4,
                            Komentar = "Brza priprema, dobar ukus.",
                            Datum = DateTime.Now.AddDays(-3)
                        }
                       
                    };

                    context.Recenzije.AddRange(recenzije);
                    await context.SaveChangesAsync();
                }

                Console.WriteLine("Baza je uspešno popunjena test podacima!");

            }
            catch (Exception ex)
            {
                Console.WriteLine("Greška u seedovanju baze: " + ex.Message);
                Console.WriteLine("Stack trace: " + ex.StackTrace);
            }
        }
    }
}