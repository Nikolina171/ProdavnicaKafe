using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProdavnicaKafe.Constants;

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

                if (!await roleMgr.RoleExistsAsync(Roles.Admin))
                    await roleMgr.CreateAsync(new IdentityRole(Roles.Admin));

                if (!await roleMgr.RoleExistsAsync(Roles.Korisnik))
                    await roleMgr.CreateAsync(new IdentityRole(Roles.Korisnik));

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
            }

            catch (Exception ex)
            {
                Console.WriteLine("Greška u seedovanju baze: " + ex.Message);
            }
        }
    }
}
