using AutoServisPro.Data;
using AutoServisPro.Helpers;
using AutoServisPro.Models;

namespace AutoServisPro.Forms
{
    public class ServisGecmisiForm : Form
    {
        private readonly Arac _arac;

        public ServisGecmisiForm(Arac arac)
        {
            _arac = arac;
            FormAyarla();
            IcerikOlustur();
            this.Shown += (_, _) =>
            {
                UiYardimci.FormKoseleriniYuvarla(this);
                UiYardimci.FormFadeIn(this);
            };
        }

        private void FormAyarla()
        {
            this.Text            = $"Servis Geçmişi – {_arac.Plaka}";
            this.Size            = new Size(920, 580);
            this.BackColor       = Tema.ArkaPlan;
            this.ForeColor       = Tema.MetinBeyaz;
            this.Font            = Tema.GovdeFont;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.DoubleBuffered  = true;
        }

        private void IcerikOlustur()
        {
            List<ServisIslemi> servisler;
            try { servisler = ServisKatmani.AracServisleri(_arac.Id); }
            catch { servisler = new(); }

            decimal toplamGelir = servisler.Sum(s => s.ToplamUcret);

            var pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Tema.Panel };
            var btnKapat = UiYardimci.ModernButon("✖  Kapat", Tema.PanelAcik, 130);
            btnKapat.Location = new Point(20, 8);
            btnKapat.Click += (_, _) => Close();
            pnlAlt.Controls.Add(btnKapat);

            var pnlUst = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Tema.Panel };
            pnlUst.Paint += (s, e) =>
            {
                using var b = new SolidBrush(Tema.Uyari);
                e.Graphics.FillRectangle(b, 0, pnlUst.Height - 2, pnlUst.Width, 2);
            };
            pnlUst.Controls.AddRange(new Control[]
            {
                new Label { Text = _arac.Plaka, Font = Tema.MonoFont, ForeColor = Tema.Vurgu,
                    Location = new Point(20, 14), AutoSize = true, BackColor = Color.Transparent },
                new Label { Text = $"{_arac.Yil}  {_arac.Marka} {_arac.Model}   {_arac.Renk}",
                    Font = Tema.GovdeFont, ForeColor = Tema.MetinBeyaz,
                    Location = new Point(20, 46), AutoSize = true, BackColor = Color.Transparent },
                new Label { Text = $"👤  {_arac.Musteri?.TamAd ?? "–"}", Font = Tema.KucukFont,
                    ForeColor = Tema.MetinGri, Location = new Point(20, 70), AutoSize = true, BackColor = Color.Transparent },
                new Label { Text = $"📋 {servisler.Count} işlem   💰 {UiYardimci.Para(toplamGelir)} toplam",
                    Font = Tema.BoldFont, ForeColor = Tema.Basari,
                    Location = new Point(480, 38), AutoSize = true, BackColor = Color.Transparent }
            });

            var grid = new DataGridView { Dock = DockStyle.Fill };
            UiYardimci.GridTemala(grid);
            grid.Columns.Add("Islem", "İşlem Türü");
            grid.Columns.Add("Teknisyen", "Teknisyen");
            grid.Columns.Add("Durum", "Durum");
            grid.Columns.Add("Giris", "Giriş Tarihi");
            grid.Columns.Add("Cikis", "Çıkış Tarihi");
            grid.Columns.Add("KM", "Giriş KM");
            grid.Columns.Add("Ucret", "Tutar");
            grid.Columns.Add("Aciklama", "Notlar");
            grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].Name != "Durum") return;
                var t = e.Value?.ToString() ?? "";
                e.CellStyle!.ForeColor = t.Contains("Tamamlandı") ? Tema.Basari
                    : t.Contains("Devam") ? Tema.Uyari
                    : t.Contains("İptal") ? Tema.Hata : Tema.Bilgi;
                e.CellStyle.Font = Tema.BoldFont;
            };
            foreach (var sv in servisler)
                grid.Rows.Add(sv.IslemTuru, sv.Teknisyen, Tema.DurumMetni(sv.Durum),
                    sv.GirisTarihi.ToString("dd.MM.yyyy"),
                    sv.CikisTarihi.HasValue ? sv.CikisTarihi.Value.ToString("dd.MM.yyyy") : "–",
                    sv.GirisKm.ToString("N0"), UiYardimci.Para(sv.ToplamUcret), sv.Aciklama);

            this.Controls.Add(pnlAlt);
            this.Controls.Add(pnlUst);
            this.Controls.Add(grid);
        }
    }
}
