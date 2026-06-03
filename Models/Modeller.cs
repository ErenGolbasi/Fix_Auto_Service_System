namespace AutoServisPro.Models
{
    public class Musteri
    {
        public int    Id           { get; set; }
        public string Ad           { get; set; } = "";
        public string Soyad        { get; set; } = "";
        public string Telefon      { get; set; } = "";
        public string Email        { get; set; } = "";
        public string Adres        { get; set; } = "";
        public DateTime KayitTarihi { get; set; } = DateTime.Now;

        public List<Arac> Araclar  { get; set; } = new();

        public string TamAd => $"{Ad} {Soyad}";
    }

    public class Arac
    {
        public int    Id        { get; set; }
        public string Plaka     { get; set; } = "";
        public string Marka     { get; set; } = "";
        public string Model     { get; set; } = "";
        public int    Yil       { get; set; } = DateTime.Now.Year;
        public string Renk      { get; set; } = "";
        public string YakitTuru { get; set; } = "Benzin";
        public string VinNo     { get; set; } = "";
        public int    Kilometre { get; set; }

        public int     MusteriId { get; set; }
        public Musteri? Musteri  { get; set; }

        public string TamAdi => $"{Marka} {Model} ({Plaka})";
    }

    public enum ServisDurumu { Bekliyor, Devam_Ediyor, Tamamlandi, Iptal }

    public class ServisIslemi
    {
        public int    Id            { get; set; }
        public int    AracId        { get; set; }
        public Arac?  Arac          { get; set; }
        public string IslemTuru     { get; set; } = "";
        public string Aciklama      { get; set; } = "";
        public string Teknisyen     { get; set; } = "";
        public ServisDurumu Durum   { get; set; } = ServisDurumu.Bekliyor;
        public decimal IscilikUcreti { get; set; }
        public decimal ParcaUcreti   { get; set; }
        public int    GirisKm       { get; set; }
        public int    CikisKm       { get; set; }
        public DateTime GirisTarihi { get; set; } = DateTime.Now;
        public DateTime? CikisTarihi { get; set; }

        public decimal MalzemeGideri { get; set; }

        public decimal ToplamUcret => IscilikUcreti + ParcaUcreti;
        public decimal NetKar       => ToplamUcret - MalzemeGideri;
        public string  Ozet => $"{Arac?.Plaka ?? "?"} – {IslemTuru}";
    }
}
