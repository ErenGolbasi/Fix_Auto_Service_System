using AutoServisPro.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoServisPro.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Musteri>      Musteriler      { get; set; } = null!;
        public DbSet<Arac>         Araclar         { get; set; } = null!;
        public DbSet<ServisIslemi> ServisIslemleri { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(BaglantiAyari.ConnectionString,
                sql => sql.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null));
        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            base.OnModelCreating(mb);

            mb.Entity<Musteri>(e =>
            {
                e.ToTable("Musteriler");
                e.HasKey(m => m.Id);
                e.Property(m => m.Ad).IsRequired().HasMaxLength(50);
                e.Property(m => m.Soyad).IsRequired().HasMaxLength(50);
                e.HasIndex(m => m.Telefon).IsUnique().HasDatabaseName("UX_Musteriler_Telefon");
                e.HasIndex(m => m.Email).IsUnique().HasDatabaseName("UX_Musteriler_Email");
            });

            mb.Entity<Arac>(e =>
            {
                e.ToTable("Araclar");
                e.HasKey(a => a.Id);
                e.HasIndex(a => a.Plaka).IsUnique().HasDatabaseName("UX_Araclar_Plaka");
                e.HasOne(a => a.Musteri)
                 .WithMany(m => m.Araclar)
                 .HasForeignKey(a => a.MusteriId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            mb.Entity<ServisIslemi>(e =>
            {
                e.ToTable("ServisIslemleri");
                e.HasKey(s => s.Id);
                e.HasOne(s => s.Arac)
                 .WithMany()
                 .HasForeignKey(s => s.AracId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.Property(s => s.MalzemeGideri).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                e.Property(s => s.IscilikUcreti).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                e.Property(s => s.ParcaUcreti).HasColumnType("decimal(18,2)").HasDefaultValue(0);
            });
        }
    }

    public static class BaglantiAyari
    {
        public static string ConnectionString { get; set; } =
            @"Server=.\SQLEXPRESS;Database=AutoServisPro;Trusted_Connection=True;TrustServerCertificate=True;";

        public static (bool basarili, string hata) BaglantiTest()
        {
            try
            {
                using var ctx = new AppDbContext();
                ctx.Database.CanConnect();
                return (true, string.Empty);
            }
            catch (Exception ex) { return (false, ex.Message); }
        }
    }

    public static class ServisKatmani
    {
        public static List<Musteri> TumMusteriler()
        {
            using var ctx = new AppDbContext();
            return ctx.Musteriler.Include(m => m.Araclar).OrderBy(m => m.Ad).ToList();
        }
        public static void MusteriEkle(Musteri m) 
        { 
            using var ctx = new AppDbContext(); 
            if (ctx.Musteriler.Any(x => x.Telefon == m.Telefon))
                throw new Exception($"Bu telefon numarası ({m.Telefon}) zaten kayıtlı!");
            if (ctx.Musteriler.Any(x => x.Email.ToLower() == m.Email.ToLower() && !string.IsNullOrEmpty(m.Email)))
                throw new Exception($"Bu e-posta adresi ({m.Email}) zaten kayıtlı!");
            ctx.Musteriler.Add(m); 
            ctx.SaveChanges(); 
        }
        public static void MusteriGuncelle(Musteri m) 
        { 
            using var ctx = new AppDbContext(); 
            if (ctx.Musteriler.Any(x => x.Telefon == m.Telefon && x.Id != m.Id))
                throw new Exception($"Bu telefon numarası ({m.Telefon}) başka müşteride kayıtlı!");
            if (ctx.Musteriler.Any(x => x.Email.ToLower() == m.Email.ToLower() && x.Id != m.Id && !string.IsNullOrEmpty(m.Email)))
                throw new Exception($"Bu e-posta adresi ({m.Email}) başka müşteride kayıtlı!");
            ctx.Musteriler.Update(m); 
            ctx.SaveChanges(); 
        }
        public static void MusteriSil(int id)
        {
            using var ctx = new AppDbContext();
            var m = ctx.Musteriler.Find(id);
            if (m != null) { ctx.Musteriler.Remove(m); ctx.SaveChanges(); }
        }

        public static List<Arac> TumAraclar()
        {
            using var ctx = new AppDbContext();
            return ctx.Araclar.Include(a => a.Musteri).OrderBy(a => a.Plaka).ToList();
        }
        public static void AracEkle(Arac a) { using var ctx = new AppDbContext(); ctx.Araclar.Add(a); ctx.SaveChanges(); }
        public static void AracGuncelle(Arac a) { using var ctx = new AppDbContext(); ctx.Araclar.Update(a); ctx.SaveChanges(); }
        public static void AracSil(int id)
        {
            using var ctx = new AppDbContext();
            var a = ctx.Araclar.Find(id);
            if (a != null) { ctx.Araclar.Remove(a); ctx.SaveChanges(); }
        }
        public static bool PlakaVarMi(string plaka, int haricId = 0)
        {
            using var ctx = new AppDbContext();
            return ctx.Araclar.Any(a => a.Plaka.ToUpper() == plaka.ToUpper() && a.Id != haricId);
        }

        public static List<ServisIslemi> TumServisler()
        {
            using var ctx = new AppDbContext();
            return ctx.ServisIslemleri
                .Include(s => s.Arac).ThenInclude(a => a!.Musteri)
                .OrderByDescending(s => s.GirisTarihi).ToList();
        }
        public static List<ServisIslemi> AracServisleri(int aracId)
        {
            using var ctx = new AppDbContext();
            return ctx.ServisIslemleri.Include(s => s.Arac)
                .Where(s => s.AracId == aracId)
                .OrderByDescending(s => s.GirisTarihi).ToList();
        }
        public static void ServisEkle(ServisIslemi s) 
        { 
            using var ctx = new AppDbContext(); 
            s.GirisTarihi = DateTime.Now;
            ctx.ServisIslemleri.Add(s); 
            ctx.SaveChanges(); 
        }
        public static void ServisGuncelle(ServisIslemi s) 
        { 
            using var ctx = new AppDbContext(); 
            ctx.ServisIslemleri.Update(s); 
            ctx.SaveChanges(); 
        }
        public static void ServisSil(int id)
        {
            using var ctx = new AppDbContext();
            var s = ctx.ServisIslemleri.Find(id);
            if (s != null) { ctx.ServisIslemleri.Remove(s); ctx.SaveChanges(); }
        }

        public static int ToplamArac() { using var ctx = new AppDbContext(); return ctx.Araclar.Count(); }
        public static int ToplamMusteri() { using var ctx = new AppDbContext(); return ctx.Musteriler.Count(); }
        public static int AktifServisSayisi()
        {
            using var ctx = new AppDbContext();
            return ctx.ServisIslemleri.Count(s => s.Durum == ServisDurumu.Bekliyor || s.Durum == ServisDurumu.Devam_Ediyor);
        }
        public static decimal ToplamGelir()
        {
            using var ctx = new AppDbContext();
            return ctx.ServisIslemleri
                .Where(s => s.Durum == ServisDurumu.Tamamlandi)
                .Sum(s => s.IscilikUcreti + s.ParcaUcreti);
        }

        /// <summary>
        /// Veritabanını ve tabloları güvenli şekilde hazırlar.
        /// Eğer tablolar eksikse önce siler sonra yeniden oluşturur.
        /// </summary>
        public static void VeritabaniniHazirla() 
        { 
            using var ctx = new AppDbContext();

            // Önce veritabanının var olup olmadığını kontrol et
            bool dbVar = ctx.Database.CanConnect();

            if (!dbVar)
            {
                // Veritabanı hiç yoksa oluştur
                ctx.Database.EnsureCreated();
                return;
            }

            // Veritabanı var ama tablolar eksik olabilir
            // Tabloları kontrol et
            try
            {
                ctx.Musteriler.Count();
                ctx.Araclar.Count();
                ctx.ServisIslemleri.Count();
                // Eğer buraya kadar geldiyse tablolar tamam
            }
            catch
            {
                // Tablolar eksik, veritabanını silip yeniden oluştur
                ctx.Database.EnsureDeleted();
                ctx.Database.EnsureCreated();
            }
        }

        public static (decimal gelir, decimal gider, decimal kar) FinansOzet(DateTime baslangic, DateTime bitis)
        {
            using var ctx = new AppDbContext();
            var servisler = ctx.ServisIslemleri
                .Where(s => s.Durum == ServisDurumu.Tamamlandi
                         && s.GirisTarihi >= baslangic
                         && s.GirisTarihi < bitis)
                .ToList();
            decimal gelir = servisler.Sum(s => s.IscilikUcreti + s.ParcaUcreti);
            decimal gider = servisler.Sum(s => s.MalzemeGideri);
            return (gelir, gider, gelir - gider);
        }

        public static (decimal gelir, decimal gider, decimal kar) GunlukFinans()
        {
            var bugun = DateTime.Today;
            return FinansOzet(bugun, bugun.AddDays(1));
        }
        public static (decimal gelir, decimal gider, decimal kar) HaftalikFinans()
        {
            var bugun = DateTime.Today;
            int gun = (int)bugun.DayOfWeek;
            if (gun == 0) gun = 7;
            var haftaBaslangic = bugun.AddDays(-(gun - 1));
            return FinansOzet(haftaBaslangic, haftaBaslangic.AddDays(7));
        }
        public static (decimal gelir, decimal gider, decimal kar) AylikFinans()
        {
            var ayBasi = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            return FinansOzet(ayBasi, ayBasi.AddMonths(1));
        }
        public static (decimal gelir, decimal gider, decimal kar) YillikFinans()
        {
            var yilBasi = new DateTime(DateTime.Today.Year, 1, 1);
            return FinansOzet(yilBasi, yilBasi.AddYears(1));
        }
    }
}
