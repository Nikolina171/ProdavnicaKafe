using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProdavnicaKafe.Models;
using ProdavnicaKafe.Models.BO;

namespace ProdavnicaKafe.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<KategorijaBO> Kategorije { get; set; }
        public DbSet<BrendBO> Brendovi { get; set; }
        public DbSet<ProizvodBO> Proizvodi { get; set; }
        public DbSet<RecenzijaBO> Recenzije { get; set; }
        public DbSet<PorudzbinaBO> Porudzbine { get; set; }
        public DbSet<StavkaPorudzbineBO> StavkePorudzbine { get; set; }
        public DbSet<PromoKodBO> PromoKodovi { get; set; }
        public DbSet<KorisceniPromoKodBO> KorisceniPromoKodovi { get; set; }
        public DbSet<IzvestajBO> Izvestaji { get; set; }
        public DbSet<KorpaBO> Korpe { get; set; }
        public DbSet<StavkaKorpeBO> StavkeKorpe { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<KorisceniPromoKodBO>()
                .HasKey(k => new { k.KorisnikId, k.PromoKodID });

            modelBuilder.Entity<KorpaBO>().ToTable("Korpa");
            modelBuilder.Entity<StavkaKorpeBO>().ToTable("StavkaKorpe");

            modelBuilder.Entity<PorudzbinaBO>()
            .Property(p => p.Status)
            .HasDefaultValue("U obradi");
        }
    }
}
