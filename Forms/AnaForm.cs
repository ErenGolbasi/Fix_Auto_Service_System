using AutoServisPro.Data;
using AutoServisPro.Helpers;
using AutoServisPro.Models;

namespace AutoServisPro.Forms
{
    public partial class AnaForm : Form
    {
        private Panel pnlDashboard  = null!;
        private Panel pnlAraclar    = null!;
        private Panel pnlMusteriler = null!;
        private Panel pnlServis     = null!;

        private Label lblKArac = null!, lblKMust = null!,
                      lblKAktif = null!, lblKGelir = null!;
        private DataGridView dashGrid = null!;

        private Label lblGunGelir = null!, lblGunGider = null!, lblGunKar = null!;
        private Label lblHftGelir = null!, lblHftGider = null!, lblHftKar = null!;
        private Label lblAyGelir  = null!, lblAyGider  = null!, lblAyKar  = null!;
        private Label lblYilGelir = null!, lblYilGider = null!, lblYilKar = null!;

        private DataGridView gridArac    = null!;
        private DataGridView gridMusteri = null!;
        private DataGridView gridServis  = null!;
        private TextBox      txtAracAra  = null!;
        private TextBox      txtMustAra  = null!;
        private TextBox      txtServAra  = null!;

        private Button? _aktifNavBtn;

        public AnaForm()
        {
            InitializeComponent();
            FormAyarla();
            DuzenOlustur();
            SayfaGoster(pnlDashboard);

            this.Shown += (_, _) =>
            {
                UiYardimci.FormKoseleriniYuvarla(this);
                UiYardimci.FormFadeIn(this);
            };
        }

        private void FormAyarla()
        {
            this.Text           = "AutoServis Pro  ·  Araç Servis Yönetim Sistemi";
            this.Size           = new Size(1400, 860);
            this.MinimumSize    = new Size(1100, 700);
            this.BackColor      = Tema.ArkaPlan;
            this.ForeColor      = Tema.MetinBeyaz;
            this.Font           = Tema.GovdeFont;
            this.StartPosition  = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint  |
                          ControlStyles.ResizeRedraw, true);
        }

        private void DuzenOlustur()
        {
            var sidebar = SidebarOlustur();
            this.Controls.Add(sidebar);

            DashboardOlustur();
            AraclarOlustur();
            MusterilerOlustur();
            ServisOlustur();

            this.Controls.Add(pnlDashboard);
            this.Controls.Add(pnlAraclar);
            this.Controls.Add(pnlMusteriler);
            this.Controls.Add(pnlServis);
        }

        private Panel SidebarOlustur()
        {
            var sb = new Panel
            {
                Dock      = DockStyle.Left,
                Width     = 220,
                BackColor = Tema.Panel
            };
            sb.Paint += (s, e) =>
            {
                using var pen = new Pen(Tema.Kenarlik, 1);
                e.Graphics.DrawLine(pen, sb.Width - 1, 0, sb.Width - 1, sb.Height);
            };

            var pnlLogo = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.Transparent };
            pnlLogo.Paint += (s, e) =>
            {
                using var grad = new System.Drawing.Drawing2D.LinearGradientBrush(
                    pnlLogo.ClientRectangle, Tema.VurguGlow, Color.Transparent,
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(grad, pnlLogo.ClientRectangle);
                using var pen = new Pen(Tema.Kenarlik);
                e.Graphics.DrawLine(pen, 0, pnlLogo.Height - 1, pnlLogo.Width, pnlLogo.Height - 1);
            };
            pnlLogo.Controls.Add(new Label
            {
                Text      = "⚡ AutoServis Pro",
                Font      = Tema.LogoFont,
                ForeColor = Tema.Vurgu,
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            });
            sb.Controls.Add(pnlLogo);

            sb.Controls.Add(new Label
            {
                Text      = "MENÜ",
                Dock      = DockStyle.Top,
                Height    = 32,
                TextAlign = ContentAlignment.BottomLeft,
                Padding   = new Padding(20, 0, 0, 4),
                Font      = Tema.KucukFont,
                ForeColor = Tema.MetinKoyu,
                BackColor = Color.Transparent
            });

            var btnDash = NavBtn("  📊  Dashboard");
            var btnArac = NavBtn("  🚗  Araçlar");
            var btnMust = NavBtn("  👤  Müşteriler");
            var btnServ = NavBtn("  ⚙  Servis İşlemleri");

            btnDash.Click += (_, _) => { DashYenile();         SayfaGoster(pnlDashboard);  AktifNavAyarla(btnDash); };
            btnArac.Click += (_, _) => { AracGridYenile();     SayfaGoster(pnlAraclar);    AktifNavAyarla(btnArac); };
            btnMust.Click += (_, _) => { MusteriGridYenile();  SayfaGoster(pnlMusteriler); AktifNavAyarla(btnMust); };
            btnServ.Click += (_, _) => { ServisGridYenile();   SayfaGoster(pnlServis);     AktifNavAyarla(btnServ); };

            sb.Controls.Add(btnServ);
            sb.Controls.Add(btnMust);
            sb.Controls.Add(btnArac);
            sb.Controls.Add(btnDash);

            var pnlAlt = new Panel { Dock = DockStyle.Bottom, Height = 80, BackColor = Color.Transparent };
            pnlAlt.Paint += (s, e) =>
            {
                using var pen = new Pen(Tema.Kenarlik);
                e.Graphics.DrawLine(pen, 0, 0, pnlAlt.Width, 0);
            };
            var lblSaat = new Label
            {
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Tema.MetinKoyu,
                Font      = Tema.GovdeFont,
                BackColor = Color.Transparent
            };
            pnlAlt.Controls.Add(new Label
            {
                Text      = "v2.0  -  AutoServis Pro",
                Dock      = DockStyle.Bottom,
                Height    = 22,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Tema.MetinKoyu,
                Font      = Tema.KucukFont,
                BackColor = Color.Transparent
            });
            pnlAlt.Controls.Add(lblSaat);
            sb.Controls.Add(pnlAlt);

            var timer = new System.Windows.Forms.Timer { Interval = 1000, Enabled = true };
            timer.Tick += (_, _) =>
                lblSaat.Text = DateTime.Now.ToString("HH:mm:ss") + "\r\n" + DateTime.Now.ToString("dd MMMM yyyy");
            timer.Start();

            AktifNavAyarla(btnDash);
            return sb;
        }

        private Button NavBtn(string metin)
        {
            var b = new Button
            {
                Text      = metin,
                Dock      = DockStyle.Top,
                Height    = 54,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f),
                ForeColor = Tema.MetinGri,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding   = new Padding(10, 0, 0, 0),
                Cursor    = Cursors.Hand
            };
            b.FlatAppearance.BorderSize          = 0;
            b.FlatAppearance.MouseOverBackColor  = Tema.PanelAcik;
            return b;
        }

        private void AktifNavAyarla(Button b)
        {
            if (_aktifNavBtn != null)
            {
                _aktifNavBtn.ForeColor = Tema.MetinGri;
                _aktifNavBtn.BackColor = Color.Transparent;
                _aktifNavBtn.Font      = new Font("Segoe UI", 10f);
            }
            b.ForeColor = Tema.Vurgu;
            b.BackColor = Tema.VurguGlow;
            b.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            _aktifNavBtn = b;
        }

        private void SayfaGoster(Panel hedef)
        {
            this.SuspendLayout();
            pnlDashboard.Visible  = false;
            pnlAraclar.Visible    = false;
            pnlMusteriler.Visible = false;
            pnlServis.Visible     = false;

            hedef.Dock    = DockStyle.Fill;
            hedef.Visible = true;
            hedef.BringToFront();
            this.ResumeLayout(true);
        }

        private void DashboardOlustur()
        {
            pnlDashboard = new Panel 
            { 
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill,
                Padding = new Padding(0)
            };

            var container = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                Padding = new Padding(30, 20, 30, 20)
            };
            pnlDashboard.Controls.Add(container);

            var pnlBaslik = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.Transparent
            };
            var lblBaslik = new Label
            {
                Text = "Dashboard",
                Font = Tema.BaslikFont,
                ForeColor = Tema.MetinBeyaz,
                Location = new Point(0, 10),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            var lblTarih = new Label
            {
                Text = DateTime.Now.ToString("dd MMMM yyyy, dddd"),
                Font = Tema.KucukFont,
                ForeColor = Tema.MetinGri,
                Location = new Point(0, 48),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlBaslik.Controls.Add(lblBaslik);
            pnlBaslik.Controls.Add(lblTarih);
            container.Controls.Add(pnlBaslik);

            // === VERİLERİ SIFIRLA BUTONU ===
            var btnSifirla = new Button
            {
                Text = "🗑  Verileri Sıfırla",
                Width = 160,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Tema.Hata,
                BackColor = Color.FromArgb(40, 15, 20),
                Cursor = Cursors.Hand,
                Location = new Point(pnlBaslik.Width - 170, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnSifirla.FlatAppearance.BorderColor = Tema.Hata;
            btnSifirla.FlatAppearance.BorderSize = 1;
            btnSifirla.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 30, 30);
            btnSifirla.Click += VerileriSifirla_Click;
            pnlBaslik.Controls.Add(btnSifirla);
            // ================================

            var tlpKartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 160,
                BackColor = Color.Transparent,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0, 10, 0, 10)
            };
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var kart1 = KartOlustur("🚗 TOPLAM ARAÇ", "0", Tema.Bilgi, out lblKArac);
            var kart2 = KartOlustur("👤 MÜŞTERİLER", "0", Tema.Mor, out lblKMust);
            var kart3 = KartOlustur("⚙ AKTİF SERVİS", "0", Tema.Uyari, out lblKAktif);
            var kart4 = KartOlustur("💰 TOPLAM GELİR", "0 ₺", Tema.Basari, out lblKGelir);

            tlpKartlar.Controls.Add(kart1, 0, 0);
            tlpKartlar.Controls.Add(kart2, 1, 0);
            tlpKartlar.Controls.Add(kart3, 2, 0);
            tlpKartlar.Controls.Add(kart4, 3, 0);

            foreach (Control c in tlpKartlar.Controls)
            {
                c.Margin = new Padding(8);
            }

            container.Controls.Add(tlpKartlar);

            var pnlFinans = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 180,
                BackColor = Color.Transparent,
                Padding   = new Padding(0, 8, 0, 8)
            };

            pnlFinans.Controls.Add(new Label
            {
                Text      = "Gelir / Gider / Kar–Zarar Özeti",
                Font      = Tema.AltBaslikFont,
                ForeColor = Tema.MetinBeyaz,
                Location  = new Point(0, 0),
                AutoSize  = true,
                BackColor = Color.Transparent
            });

            int[] cx = { 140, 300, 460, 620 };
            string[] periyotlar = { "GÜNLÜK", "HAFTALIK", "AYLIK", "YILLIK" };
            for (int i = 0; i < 4; i++)
            {
                pnlFinans.Controls.Add(new Label
                {
                    Text      = periyotlar[i],
                    Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    ForeColor = Tema.Vurgu,
                    Location  = new Point(cx[i], 28),
                    AutoSize  = true,
                    BackColor = Color.Transparent
                });
            }

            string[] satirlar = { "💰 Gelir", "📦 Gider (Malzeme)", "📈 Kar / Zarar" };
            Color[]  satirRenkler = { Tema.Basari, Tema.Hata, Tema.Uyari };
            int[] ry = { 52, 88, 124 };
            for (int i = 0; i < 3; i++)
            {
                pnlFinans.Controls.Add(new Label
                {
                    Text      = satirlar[i],
                    Font      = Tema.BoldFont,
                    ForeColor = satirRenkler[i],
                    Location  = new Point(0, ry[i]),
                    AutoSize  = true,
                    BackColor = Color.Transparent
                });
            }

            Label MkLbl(int x, int y) {
                var l = new Label { Location = new Point(x, y), AutoSize = true,
                    Font = Tema.BoldFont, ForeColor = Tema.MetinBeyaz, BackColor = Color.Transparent };
                pnlFinans.Controls.Add(l);
                return l;
            }
            lblGunGelir = MkLbl(cx[0], ry[0]); lblHftGelir = MkLbl(cx[1], ry[0]);
            lblAyGelir  = MkLbl(cx[2], ry[0]); lblYilGelir = MkLbl(cx[3], ry[0]);
            lblGunGider = MkLbl(cx[0], ry[1]); lblHftGider = MkLbl(cx[1], ry[1]);
            lblAyGider  = MkLbl(cx[2], ry[1]); lblYilGider = MkLbl(cx[3], ry[1]);
            lblGunKar   = MkLbl(cx[0], ry[2]); lblHftKar   = MkLbl(cx[1], ry[2]);
            lblAyKar    = MkLbl(cx[2], ry[2]); lblYilKar   = MkLbl(cx[3], ry[2]);

            var sep = new Panel { BackColor = Tema.Kenarlik, Dock = DockStyle.Bottom, Height = 1 };
            pnlFinans.Controls.Add(sep);

            container.Controls.Add(pnlFinans);

            var pnlAltBaslik = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.Transparent
            };
            pnlAltBaslik.Controls.Add(new Label
            {
                Text = "Son Servis İşlemleri",
                Font = Tema.AltBaslikFont,
                ForeColor = Tema.MetinBeyaz,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            });
            container.Controls.Add(pnlAltBaslik);

            dashGrid = new DataGridView
            {
                Dock            = DockStyle.Fill,
                BackgroundColor = Tema.ArkaPlan
            };
            UiYardimci.GridTemala(dashGrid);
            dashGrid.Columns.Add("Arac",   "ARAÇ");
            dashGrid.Columns.Add("Islem",  "İŞLEM");
            dashGrid.Columns.Add("Teknik", "TEKNİSYEN");
            dashGrid.Columns.Add("Durum",  "DURUM");
            dashGrid.Columns.Add("Giris",  "GİRİŞ");
            dashGrid.Columns.Add("Ucret",  "TUTAR");
            dashGrid.Columns.Add("Kar",    "KAR");
            dashGrid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var col = dashGrid.Columns[e.ColumnIndex].Name;
                if (col == "Durum")
                {
                    var t = e.Value?.ToString() ?? "";
                    e.CellStyle!.ForeColor = t.Contains("Tamamlandı") ? Tema.Basari
                        : t.Contains("Devam") ? Tema.Uyari
                        : t.Contains("İptal") ? Tema.Hata : Tema.Bilgi;
                    e.CellStyle.Font = Tema.BoldFont;
                }
                else if (col == "Kar")
                {
                    var v = e.Value?.ToString() ?? "";
                    e.CellStyle!.ForeColor = v.StartsWith("-") ? Tema.Hata : Tema.Basari;
                    e.CellStyle.Font = Tema.BoldFont;
                }
            };
            container.Controls.Add(dashGrid);

            DashYenile();
        }

        private Panel KartOlustur(string baslik, string deger, Color renk, out Label lblDeger)
        {
            var kart = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(0)
            };

            typeof(Panel).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(kart, true);

            kart.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var rect = new Rectangle(2, 2, kart.Width - 5, kart.Height - 5);
                int r = 12;

                using var bgBrush = new SolidBrush(Tema.PanelCam);
                using var path = RoundedRect(rect, r);
                g.FillPath(bgBrush, path);

                using var glowPen = new Pen(Color.FromArgb(80, renk.R, renk.G, renk.B), 3);
                g.DrawLine(glowPen, r, 2, kart.Width - r, 2);

                using var accentBrush = new SolidBrush(renk);
                g.FillRectangle(accentBrush, 2, r, 4, kart.Height - r * 2 - 4);

                using var borderPen = new Pen(Color.FromArgb(60, renk.R, renk.G, renk.B), 1);
                g.DrawPath(borderPen, path);
            };

            var lblBaslik = new Label
            {
                Text = baslik,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = renk,
                Location = new Point(16, 14),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            kart.Controls.Add(lblBaslik);

            lblDeger = new Label
            {
                Text = deger,
                Font = new Font("Segoe UI", 26f, FontStyle.Bold),
                ForeColor = Tema.MetinBeyaz,
                Location = new Point(16, 42),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            kart.Controls.Add(lblDeger);

            return kart;
        }

        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void DashYenile()
        {
            try
            {
                lblKArac.Text  = ServisKatmani.ToplamArac().ToString();
                lblKMust.Text  = ServisKatmani.ToplamMusteri().ToString();
                lblKAktif.Text = ServisKatmani.AktifServisSayisi().ToString();
                lblKGelir.Text = UiYardimci.Para(ServisKatmani.ToplamGelir());

                void DoldurFinans(Label lGelir, Label lGider, Label lKar,
                                  decimal gelir, decimal gider, decimal kar)
                {
                    lGelir.Text      = UiYardimci.Para(gelir);
                    lGelir.ForeColor = Tema.Basari;
                    lGider.Text      = UiYardimci.Para(gider);
                    lGider.ForeColor = gider > 0 ? Tema.Hata : Tema.MetinGri;
                    lKar.Text        = (kar >= 0 ? "+" : "") + UiYardimci.Para(kar);
                    lKar.ForeColor   = kar >= 0 ? Tema.Basari : Tema.Hata;
                }

                var (gg, gd, gk) = ServisKatmani.GunlukFinans();
                DoldurFinans(lblGunGelir, lblGunGider, lblGunKar, gg, gd, gk);

                var (hg, hd, hk) = ServisKatmani.HaftalikFinans();
                DoldurFinans(lblHftGelir, lblHftGider, lblHftKar, hg, hd, hk);

                var (ag, ad, ak) = ServisKatmani.AylikFinans();
                DoldurFinans(lblAyGelir, lblAyGider, lblAyKar, ag, ad, ak);

                var (yg, yd, yk) = ServisKatmani.YillikFinans();
                DoldurFinans(lblYilGelir, lblYilGider, lblYilKar, yg, yd, yk);

                dashGrid.Rows.Clear();
                foreach (var s in ServisKatmani.TumServisler().Take(30))
                {
                    decimal kar = s.ToplamUcret - s.MalzemeGideri;
                    dashGrid.Rows.Add(
                        s.Arac?.TamAdi ?? "-",
                        s.IslemTuru,
                        s.Teknisyen,
                        Tema.DurumMetni(s.Durum),
                        s.GirisTarihi.ToString("dd.MM.yyyy"),
                        UiYardimci.Para(s.ToplamUcret),
                        (kar >= 0 ? "+" : "") + UiYardimci.Para(kar));
                }
                if (dashGrid.Rows.Count > 0)
                {
                    dashGrid.ClearSelection();
                }
            }
            catch (Exception ex) 
            { 
                System.Diagnostics.Debug.WriteLine($"[DashYenile HATA] {ex.Message}");
            }
        }

        // === VERİLERİ SIFIRLA İŞLEMİ (SQL KULLANMADAN - EF Core Only) ===
        private void VerileriSifirla_Click(object? sender, EventArgs e)
        {
            var sonuc = MessageBox.Show(
                "Tüm verileri sıfırlamak üzeresiniz!\n\n" +
                "Bu işlem:\n" +
                "• Tüm müşterileri silecek\n" +
                "• Tüm araçları silecek\n" +
                "• Tüm servis işlemlerini silecek\n\n" +
                "Bu işlem geri alınamaz. Devam etmek istiyor musunuz?",
                "⚠  Verileri Sıfırla – Onay",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (sonuc != DialogResult.Yes) return;

            try
            {
                using var ctx = new AppDbContext();

                // 1. Önce tüm servis işlemlerini sil (child tablo)
                var tumServisler = ctx.ServisIslemleri.ToList();
                ctx.ServisIslemleri.RemoveRange(tumServisler);
                ctx.SaveChanges();

                // 2. Sonra tüm araçları sil (child tablo)
                var tumAraclar = ctx.Araclar.ToList();
                ctx.Araclar.RemoveRange(tumAraclar);
                ctx.SaveChanges();

                // 3. En son tüm müşterileri sil (parent tablo)
                var tumMusteriler = ctx.Musteriler.ToList();
                ctx.Musteriler.RemoveRange(tumMusteriler);
                ctx.SaveChanges();

                // Cache'leri temizle
                _araclarCache = new List<Arac>();
                _musteriCache = new List<Musteri>();
                _servisCache = new List<ServisIslemi>();

                // Tüm gridleri yenile
                DashYenile();
                AracGridYenile();
                MusteriGridYenile();
                ServisGridYenile();

                MessageBox.Show(
                    "✔  Tüm veriler başarıyla sıfırlandı.",
                    "Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                UiYardimci.Hata("Veriler sıfırlanırken hata oluştu:\n\n" + ex.Message);
            }
        }
        // ================================================================

        private void AraclarOlustur()
        {
            pnlAraclar = new Panel 
            { 
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 20, 30, 20)
            };

            var pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Color.Transparent
            };

            var lblBaslik = new Label
            {
                Text = "Araçlar",
                Font = Tema.BaslikFont,
                ForeColor = Tema.MetinBeyaz,
                Location = new Point(0, 0),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlUst.Controls.Add(lblBaslik);

            var btnYeni = ModernToolbarBtn("+ Yeni Araç", Tema.Uyari, 130);
            btnYeni.Location = new Point(0, 50);
            btnYeni.Click += AracEkle_Click;
            pnlUst.Controls.Add(btnYeni);

            var btnDuzenle = ModernToolbarBtn("Düzenle", Tema.Bilgi, 120);
            btnDuzenle.Location = new Point(140, 50);
            btnDuzenle.Click += AracDuzenle_Click;
            pnlUst.Controls.Add(btnDuzenle);

            var btnGecmis = ModernToolbarBtn("Servis Geçmişi", Tema.Mor, 160);
            btnGecmis.Location = new Point(270, 50);
            btnGecmis.Click += AracGecmis_Click;
            pnlUst.Controls.Add(btnGecmis);

            var btnSil = ModernToolbarBtn("Sil", Tema.Hata, 100);
            btnSil.Location = new Point(440, 50);
            btnSil.Click += AracSil_Click;
            pnlUst.Controls.Add(btnSil);

            txtAracAra = new TextBox
            {
                Width = 220,
                Height = 36,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Tema.GovdeFont,
                Location = new Point(pnlUst.Width - 240, 52),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            txtAracAra.TextChanged += (_, _) => AracGridFiltrele();
            pnlUst.Controls.Add(txtAracAra);

            var lblAra = new Label
            {
                Text = "Ara:",
                Font = Tema.GovdeFont,
                ForeColor = Tema.MetinGri,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(pnlUst.Width - 270, 58),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            pnlUst.Controls.Add(lblAra);

            var separator = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Tema.Kenarlik
            };
            pnlUst.Controls.Add(separator);

            pnlAraclar.Controls.Add(pnlUst);

            // Grid'i Anchor ile konumlandır, Dock=Fill yerine
            gridArac = new DataGridView 
            { 
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(30, 150),
                Size = new Size(pnlAraclar.Width - 60, pnlAraclar.Height - 170),
                BackgroundColor = Tema.ArkaPlan
            };
            gridArac.Resize += (_, _) =>
            {
                gridArac.Size = new Size(pnlAraclar.Width - 60, pnlAraclar.Height - 170);
            };
            UiYardimci.GridTemala(gridArac);
            gridArac.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id",      HeaderText = "ID",       Width = 55  });
            gridArac.Columns.Add(new DataGridViewTextBoxColumn { Name = "Plaka",   HeaderText = "PLAKA"                 });
            gridArac.Columns.Add(new DataGridViewTextBoxColumn { Name = "Marka",   HeaderText = "MARKA"                 });
            gridArac.Columns.Add(new DataGridViewTextBoxColumn { Name = "Model",   HeaderText = "MODEL"                 });
            gridArac.Columns.Add(new DataGridViewTextBoxColumn { Name = "Yil",     HeaderText = "YIL",      Width = 70  });
            gridArac.Columns.Add(new DataGridViewTextBoxColumn { Name = "Km",      HeaderText = "KM",       Width = 100 });
            gridArac.Columns.Add(new DataGridViewTextBoxColumn { Name = "Yakit",   HeaderText = "YAKIT",    Width = 90  });
            gridArac.Columns.Add(new DataGridViewTextBoxColumn { Name = "Renk",    HeaderText = "RENK",     Width = 90  });
            gridArac.Columns.Add(new DataGridViewTextBoxColumn { Name = "Musteri", HeaderText = "MUSTERI"              });
            pnlAraclar.Controls.Add(gridArac);

            AracGridYenile();
        }

        private Button ModernToolbarBtn(string metin, Color renk, int genislik)
        {
            var btn = new Button
            {
                Text = metin,
                Width = genislik,
                Height = 38,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = renk == Tema.Hata ? Tema.Hata : Tema.ArkaPlan,
                BackColor = renk == Tema.Hata ? Tema.PanelAcik : renk,
                Cursor = Cursors.Hand
            };

            if (renk == Tema.Hata)
            {
                btn.FlatAppearance.BorderColor = Tema.Hata;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 255, 70, 90);
            }
            else
            {
                btn.FlatAppearance.BorderColor = ControlPaint.Light(renk, 0.2f);
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(renk, 0.15f);
            }

            return btn;
        }

        private List<Arac> _araclarCache = new();

        private void AracGridYenile()
        {
            try { _araclarCache = ServisKatmani.TumAraclar(); AracGridFiltrele(); }
            catch (Exception ex) { UiYardimci.Hata("Veri yuklenemedi: " + ex.Message); }
        }

        private void AracGridFiltrele()
        {
            string ara = txtAracAra?.Text.ToLower() ?? "";

            var filtreli = _araclarCache.Where(a => 
            {
                if (string.IsNullOrEmpty(ara)) return true;
                return a.Plaka.ToLower().Contains(ara) ||
                       a.Marka.ToLower().Contains(ara) ||
                       a.Model.ToLower().Contains(ara) ||
                       (a.Musteri?.TamAd.ToLower().Contains(ara) ?? false);
            }).ToList();

            gridArac.Rows.Clear();

            if (gridArac.Columns.Count == 0)
            {
                gridArac.Columns.Add("Id", "ID");
                gridArac.Columns.Add("Plaka", "PLAKA");
                gridArac.Columns.Add("Marka", "MARKA");
                gridArac.Columns.Add("Model", "MODEL");
                gridArac.Columns.Add("Yil", "YIL");
                gridArac.Columns.Add("Km", "KM");
                gridArac.Columns.Add("Yakit", "YAKIT");
                gridArac.Columns.Add("Renk", "RENK");
                gridArac.Columns.Add("Musteri", "MUSTERI");
            }

            foreach (var a in filtreli.OrderBy(a => a.Id))
            {
                int rowIndex = gridArac.Rows.Add();
                var row = gridArac.Rows[rowIndex];
                row.Cells["Id"].Value = a.Id;
                row.Cells["Plaka"].Value = a.Plaka;
                row.Cells["Marka"].Value = a.Marka;
                row.Cells["Model"].Value = a.Model;
                row.Cells["Yil"].Value = a.Yil;
                row.Cells["Km"].Value = a.Kilometre.ToString("N0");
                row.Cells["Yakit"].Value = a.YakitTuru;
                row.Cells["Renk"].Value = a.Renk;
                row.Cells["Musteri"].Value = a.Musteri?.TamAd ?? "-";
            }

            if (gridArac.Rows.Count > 0)
            {
                gridArac.ClearSelection();
            }
        }

        private void AracEkle_Click(object? s, EventArgs e)
        {
            using var f = new AracForm(null);
            if (f.ShowDialog() == DialogResult.OK) { AracGridYenile(); DashYenile(); }
        }
        private void AracDuzenle_Click(object? s, EventArgs e)
        {
            if (!AracSec(out Arac? a)) return;
            using var f = new AracForm(a);
            if (f.ShowDialog() == DialogResult.OK) { AracGridYenile(); DashYenile(); }
        }
        private void AracGecmis_Click(object? s, EventArgs e)
        {
            if (!AracSec(out Arac? a)) return;
            using var f = new ServisGecmisiForm(a!);
            f.ShowDialog();
        }
        private void AracSil_Click(object? s, EventArgs e)
        {
            if (!AracSec(out Arac? a)) return;
            if (!UiYardimci.SilmeOnay(a!.TamAdi)) return;
            try { ServisKatmani.AracSil(a.Id); AracGridYenile(); MusteriGridYenile(); DashYenile(); }
            catch (Exception ex) { UiYardimci.Hata(ex.Message); }
        }
        private bool AracSec(out Arac? arac)
        {
            arac = null;
            if (gridArac.SelectedRows.Count == 0) { UiYardimci.Bilgi("Lutfen bir arac secin."); return false; }
            int id = Convert.ToInt32(gridArac.SelectedRows[0].Cells["Id"].Value);
            arac = _araclarCache.FirstOrDefault(a => a.Id == id);
            return arac != null;
        }

        private void MusterilerOlustur()
        {
            pnlMusteriler = new Panel 
            { 
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 20, 30, 20)
            };

            var pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Color.Transparent
            };

            var lblBaslik = new Label
            {
                Text = "Müşteriler",
                Font = Tema.BaslikFont,
                ForeColor = Tema.MetinBeyaz,
                Location = new Point(0, 0),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlUst.Controls.Add(lblBaslik);

            var btnYeni = ModernToolbarBtn("+ Yeni Müşteri", Tema.Vurgu, 140);
            btnYeni.Location = new Point(0, 50);
            btnYeni.Click += MusteriEkle_Click;
            pnlUst.Controls.Add(btnYeni);

            var btnDuzenle = ModernToolbarBtn("Düzenle", Tema.Bilgi, 120);
            btnDuzenle.Location = new Point(150, 50);
            btnDuzenle.Click += MusteriDuzenle_Click;
            pnlUst.Controls.Add(btnDuzenle);

            var btnSil = ModernToolbarBtn("Sil", Tema.Hata, 100);
            btnSil.Location = new Point(280, 50);
            btnSil.Click += MusteriSil_Click;
            pnlUst.Controls.Add(btnSil);

            txtMustAra = new TextBox
            {
                Width = 220,
                Height = 36,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Tema.GovdeFont,
                Location = new Point(pnlUst.Width - 240, 52),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            txtMustAra.TextChanged += (_, _) => MusteriGridFiltrele();
            pnlUst.Controls.Add(txtMustAra);

            var lblAra = new Label
            {
                Text = "Ara:",
                Font = Tema.GovdeFont,
                ForeColor = Tema.MetinGri,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(pnlUst.Width - 270, 58),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            pnlUst.Controls.Add(lblAra);

            var separator = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Tema.Kenarlik
            };
            pnlUst.Controls.Add(separator);

            pnlMusteriler.Controls.Add(pnlUst);

            // Grid'i Anchor ile konumlandır, Dock=Fill yerine
            gridMusteri = new DataGridView 
            { 
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(30, 150),
                Size = new Size(pnlMusteriler.Width - 60, pnlMusteriler.Height - 170),
                BackgroundColor = Tema.ArkaPlan
            };
            gridMusteri.Resize += (_, _) =>
            {
                gridMusteri.Size = new Size(pnlMusteriler.Width - 60, pnlMusteriler.Height - 170);
            };
            UiYardimci.GridTemala(gridMusteri);
            gridMusteri.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id",      HeaderText = "ID",           Width = 55  });
            gridMusteri.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ad",      HeaderText = "AD SOYAD"                  });
            gridMusteri.Columns.Add(new DataGridViewTextBoxColumn { Name = "Telefon", HeaderText = "TELEFON"                   });
            gridMusteri.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email",   HeaderText = "E-POSTA"                   });
            gridMusteri.Columns.Add(new DataGridViewTextBoxColumn { Name = "Adres",   HeaderText = "ADRES"                     });
            gridMusteri.Columns.Add(new DataGridViewTextBoxColumn { Name = "Arac",    HeaderText = "ARAC SAYISI",  Width = 105 });
            gridMusteri.Columns.Add(new DataGridViewTextBoxColumn { Name = "Tarih",   HeaderText = "KAYIT TARIHI"              });
            pnlMusteriler.Controls.Add(gridMusteri);

            MusteriGridYenile();
        }

        private List<Musteri> _musteriCache = new();

        private void MusteriGridYenile()
        {
            try 
            { 
                _musteriCache = ServisKatmani.TumMusteriler(); 
                MusteriGridFiltrele(); 
            }
            catch (Exception ex) { UiYardimci.Hata("Veri yuklenemedi: " + ex.Message); }
        }

        private void MusteriGridFiltrele()
        {
            string ara = txtMustAra?.Text.ToLower() ?? "";

            var filtreli = _musteriCache.Where(m => 
            {
                if (string.IsNullOrEmpty(ara)) return true;
                return m.TamAd.ToLower().Contains(ara) ||
                       m.Telefon.ToLower().Contains(ara) ||
                       m.Email.ToLower().Contains(ara);
            }).ToList();

            gridMusteri.Rows.Clear();

            if (gridMusteri.Columns.Count == 0)
            {
                gridMusteri.Columns.Add("Id", "ID");
                gridMusteri.Columns.Add("Ad", "AD SOYAD");
                gridMusteri.Columns.Add("Telefon", "TELEFON");
                gridMusteri.Columns.Add("Email", "E-POSTA");
                gridMusteri.Columns.Add("Adres", "ADRES");
                gridMusteri.Columns.Add("Arac", "ARAC SAYISI");
                gridMusteri.Columns.Add("Tarih", "KAYIT TARIHI");
            }

            foreach (var m in filtreli.OrderBy(m => m.Id))
            {
                int rowIndex = gridMusteri.Rows.Add();
                var row = gridMusteri.Rows[rowIndex];
                row.Cells["Id"].Value = m.Id;
                row.Cells["Ad"].Value = m.TamAd;
                row.Cells["Telefon"].Value = m.Telefon;
                row.Cells["Email"].Value = m.Email;
                row.Cells["Adres"].Value = m.Adres;
                row.Cells["Arac"].Value = m.Araclar.Count + " arac";
                row.Cells["Tarih"].Value = m.KayitTarihi.ToString("dd.MM.yyyy");
            }

            if (gridMusteri.Rows.Count > 0)
            {
                gridMusteri.ClearSelection();
            }
        }

        private void MusteriEkle_Click(object? s, EventArgs e)
        {
            using var f = new MusteriForm(null);
            if (f.ShowDialog() == DialogResult.OK) { MusteriGridYenile(); DashYenile(); }
        }
        private void MusteriDuzenle_Click(object? s, EventArgs e)
        {
            if (!MusteriSec(out Musteri? m)) return;
            using var f = new MusteriForm(m);
            if (f.ShowDialog() == DialogResult.OK) { MusteriGridYenile(); DashYenile(); }
        }
        private void MusteriSil_Click(object? s, EventArgs e)
        {
            if (!MusteriSec(out Musteri? m)) return;
            if (!UiYardimci.SilmeOnay(m!.TamAd)) return;
            try { ServisKatmani.MusteriSil(m.Id); MusteriGridYenile(); AracGridYenile(); DashYenile(); }
            catch (Exception ex) { UiYardimci.Hata(ex.Message); }
        }
        private bool MusteriSec(out Musteri? musteri)
        {
            musteri = null;
            if (gridMusteri.SelectedRows.Count == 0) { UiYardimci.Bilgi("Lutfen bir musteri secin."); return false; }
            int id = Convert.ToInt32(gridMusteri.SelectedRows[0].Cells["Id"].Value);
            musteri = _musteriCache.FirstOrDefault(m => m.Id == id);
            return musteri != null;
        }

        private void ServisOlustur()
        {
            pnlServis = new Panel 
            { 
                BackColor = Tema.ArkaPlan,
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 20, 30, 20)
            };

            var pnlUst = new Panel
            {
                Dock = DockStyle.Top,
                Height = 130,
                BackColor = Color.Transparent
            };

            var lblBaslik = new Label
            {
                Text = "Servis İşlemleri",
                Font = Tema.BaslikFont,
                ForeColor = Tema.MetinBeyaz,
                Location = new Point(0, 0),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            pnlUst.Controls.Add(lblBaslik);

            var btnYeni = ModernToolbarBtn("+ Yeni İşlem", Tema.Basari, 130);
            btnYeni.Location = new Point(0, 50);
            btnYeni.Click += ServisEkle_Click;
            pnlUst.Controls.Add(btnYeni);

            var btnDuzenle = ModernToolbarBtn("Güncelle", Tema.Bilgi, 130);
            btnDuzenle.Location = new Point(140, 50);
            btnDuzenle.Click += ServisDuzenle_Click;
            pnlUst.Controls.Add(btnDuzenle);

            var btnSil = ModernToolbarBtn("Sil", Tema.Hata, 100);
            btnSil.Location = new Point(280, 50);
            btnSil.Click += ServisSil_Click;
            pnlUst.Controls.Add(btnSil);

            txtServAra = new TextBox
            {
                Width = 220,
                Height = 36,
                BackColor = Tema.PanelAcik,
                ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle,
                Font = Tema.GovdeFont,
                Location = new Point(pnlUst.Width - 240, 52),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            txtServAra.TextChanged += (_, _) => ServisGridFiltrele();
            pnlUst.Controls.Add(txtServAra);

            var lblAra = new Label
            {
                Text = "Ara:",
                Font = Tema.GovdeFont,
                ForeColor = Tema.MetinGri,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(pnlUst.Width - 270, 58),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            pnlUst.Controls.Add(lblAra);

            var separator = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Tema.Kenarlik
            };
            pnlUst.Controls.Add(separator);

            pnlServis.Controls.Add(pnlUst);

            // Grid'i Anchor ile konumlandır, Dock=Fill yerine
            gridServis = new DataGridView 
            { 
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(30, 150),
                Size = new Size(pnlServis.Width - 60, pnlServis.Height - 170),
                BackgroundColor = Tema.ArkaPlan
            };
            gridServis.Resize += (_, _) =>
            {
                gridServis.Size = new Size(pnlServis.Width - 60, pnlServis.Height - 170);
            };
            UiYardimci.GridTemala(gridServis);
            gridServis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id",        HeaderText = "ID",       Width = 55  });
            gridServis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Arac",      HeaderText = "ARAC"                  });
            gridServis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Musteri",   HeaderText = "MUSTERI"              });
            gridServis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Islem",     HeaderText = "ISLEM TURU"            });
            gridServis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Teknisyen", HeaderText = "TEKNISYEN"             });
            gridServis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Durum",     HeaderText = "DURUM",    Width = 130 });
            gridServis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Giris",     HeaderText = "GIRIS"                 });
            gridServis.Columns.Add(new DataGridViewTextBoxColumn { Name = "Ucret",     HeaderText = "TUTAR",    Width = 110 });
            gridServis.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || gridServis.Columns[e.ColumnIndex].Name != "Durum") return;
                var t = e.Value?.ToString() ?? "";
                e.CellStyle!.ForeColor = t.Contains("Tamamlandı") ? Tema.Basari
                    : t.Contains("Devam") ? Tema.Uyari
                    : t.Contains("İptal") ? Tema.Hata : Tema.Bilgi;
                e.CellStyle.Font = Tema.BoldFont;
            };
            pnlServis.Controls.Add(gridServis);

            ServisGridYenile();
        }

        private List<ServisIslemi> _servisCache = new();

        private void ServisGridYenile()
        {
            try { _servisCache = ServisKatmani.TumServisler(); ServisGridFiltrele(); }
            catch (Exception ex) { UiYardimci.Hata("Veri yuklenemedi: " + ex.Message); }
        }

        private void ServisGridFiltrele()
        {
            string ara = txtServAra?.Text.ToLower() ?? "";

            var filtreli = _servisCache.Where(s => 
            {
                if (string.IsNullOrEmpty(ara)) return true;
                return (s.Arac?.Plaka.ToLower().Contains(ara) ?? false) ||
                       s.IslemTuru.ToLower().Contains(ara) ||
                       s.Teknisyen.ToLower().Contains(ara) ||
                       (s.Arac?.Musteri?.TamAd.ToLower().Contains(ara) ?? false);
            }).ToList();

            gridServis.Rows.Clear();

            if (gridServis.Columns.Count == 0)
            {
                gridServis.Columns.Add("Id", "ID");
                gridServis.Columns.Add("Arac", "ARAC");
                gridServis.Columns.Add("Musteri", "MUSTERI");
                gridServis.Columns.Add("Islem", "ISLEM TURU");
                gridServis.Columns.Add("Teknisyen", "TEKNISYEN");
                gridServis.Columns.Add("Durum", "DURUM");
                gridServis.Columns.Add("Giris", "GIRIS");
                gridServis.Columns.Add("Ucret", "TUTAR");
            }

            foreach (var s in filtreli.OrderByDescending(s => s.GirisTarihi))
            {
                int rowIndex = gridServis.Rows.Add();
                var row = gridServis.Rows[rowIndex];
                row.Cells["Id"].Value = s.Id;
                row.Cells["Arac"].Value = (s.Arac?.Plaka ?? "") + "  " + (s.Arac?.Marka ?? "") + " " + (s.Arac?.Model ?? "");
                row.Cells["Musteri"].Value = s.Arac?.Musteri?.TamAd ?? "-";
                row.Cells["Islem"].Value = s.IslemTuru;
                row.Cells["Teknisyen"].Value = s.Teknisyen;
                row.Cells["Durum"].Value = Tema.DurumMetni(s.Durum);
                row.Cells["Giris"].Value = s.GirisTarihi.ToString("dd.MM.yyyy");
                row.Cells["Ucret"].Value = UiYardimci.Para(s.ToplamUcret);
            }

            if (gridServis.Rows.Count > 0)
            {
                gridServis.ClearSelection();
            }
        }

        private void ServisEkle_Click(object? s, EventArgs e)
        {
            using var f = new ServisForm(null);
            if (f.ShowDialog() == DialogResult.OK) { ServisGridYenile(); DashYenile(); }
        }
        private void ServisDuzenle_Click(object? s, EventArgs e)
        {
            if (!ServisSec(out ServisIslemi? sv)) return;
            using var f = new ServisForm(sv);
            if (f.ShowDialog() == DialogResult.OK) { ServisGridYenile(); DashYenile(); }
        }
        private void ServisSil_Click(object? s, EventArgs e)
        {
            if (!ServisSec(out ServisIslemi? sv)) return;
            if (!UiYardimci.SilmeOnay(sv!.Ozet)) return;
            try { ServisKatmani.ServisSil(sv.Id); ServisGridYenile(); DashYenile(); }
            catch (Exception ex) { UiYardimci.Hata(ex.Message); }
        }
        private bool ServisSec(out ServisIslemi? servis)
        {
            servis = null;
            if (gridServis.SelectedRows.Count == 0) { UiYardimci.Bilgi("Lutfen bir kayit secin."); return false; }
            int id = Convert.ToInt32(gridServis.SelectedRows[0].Cells["Id"].Value);
            servis = _servisCache.FirstOrDefault(s => s.Id == id);
            return servis != null;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ResumeLayout(false);
        }
    }
}