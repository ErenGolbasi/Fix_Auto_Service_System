using AutoServisPro.Data;
using AutoServisPro.Helpers;

namespace AutoServisPro.Forms
{
    public class BaglantiForm : Form
    {
        private TextBox txtServer   = null!;
        private TextBox txtDatabase = null!;
        private Label   lblDurum   = null!;
        private Button  btnBaglan  = null!;
        private Panel   pnlDurum   = null!;

        public BaglantiForm()
        {
            FormAyarla();
            IcerikOlustur();
            this.Shown += (_, _) =>
            {
                UiYardimci.FormKoseleriniYuvarla(this);
                UiYardimci.FormFadeIn(this);
                UiYardimci.FocusGlowBagla(this);
                Application.DoEvents();
                BaglantiDene();
            };
        }

        private void FormAyarla()
        {
            this.Text            = "AutoServis Pro – Bağlantı";
            this.Size            = new Size(520, 520);
            this.BackColor       = Tema.ArkaPlan;
            this.ForeColor       = Tema.MetinBeyaz;
            this.Font            = Tema.GovdeFont;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.DoubleBuffered  = true;
        }

        private void IcerikOlustur()
        {
            var pnlUst = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = Tema.Panel };
            pnlUst.Paint += (s, e) =>
            {
                using var grad = new System.Drawing.Drawing2D.LinearGradientBrush(
                    pnlUst.ClientRectangle, Tema.VurguGlow, Tema.Panel,
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(grad, pnlUst.ClientRectangle);
            };

            var lblLogo = new Label
            {
                Text = "⚡ AutoServis Pro", Font = Tema.LogoFont, ForeColor = Tema.Vurgu,
                BackColor = Color.Transparent, AutoSize = true,
            };
            var lblSub = new Label
            {
                Text = "Araç Servis Yönetim Sistemi", Font = Tema.KucukFont,
                ForeColor = Tema.MetinGri, BackColor = Color.Transparent, AutoSize = true,
            };
            pnlUst.Controls.Add(lblLogo);
            pnlUst.Controls.Add(lblSub);
            pnlUst.Resize += (_, _) =>
            {
                lblLogo.Location = new Point((pnlUst.Width - lblLogo.Width) / 2, 32);
                lblSub.Location  = new Point((pnlUst.Width - lblSub.Width) / 2,  75);
            };

            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(36, 20, 36, 20) };
            int y = 20;

            var lblSrv = UiYardimci.Lbl("SQL SERVER ADRESİ");
            lblSrv.Location = new Point(36, y); pnl.Controls.Add(lblSrv); y += 22;
            txtServer = UiYardimci.ModernTxt(440);
            txtServer.Location = new Point(36, y);
            txtServer.Text = @".\SQLEXPRESS";
            txtServer.Font = Tema.MonoFont;
            pnl.Controls.Add(txtServer); y += 44;

            var lblDb = UiYardimci.Lbl("VERİTABANI ADI");
            lblDb.Location = new Point(36, y); pnl.Controls.Add(lblDb); y += 22;
            txtDatabase = UiYardimci.ModernTxt(440);
            txtDatabase.Location = new Point(36, y);
            txtDatabase.Text = "AutoServisPro";
            txtDatabase.Font = Tema.MonoFont;
            pnl.Controls.Add(txtDatabase); y += 44;

            pnlDurum = new Panel { Location = new Point(36, y), Size = new Size(440, 44), BackColor = Tema.PanelAcik };
            pnlDurum.Paint += (s, e) =>
            {
                using var pen = new Pen(Tema.Kenarlik);
                e.Graphics.DrawRectangle(pen, 0, 0, pnlDurum.Width - 1, pnlDurum.Height - 1);
            };
            lblDurum = new Label
            {
                Text = "⏳  Bağlantı bekleniyor...", ForeColor = Tema.MetinGri, Font = Tema.GovdeFont,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0), BackColor = Color.Transparent,
            };
            pnlDurum.Controls.Add(lblDurum);
            pnl.Controls.Add(pnlDurum); y += 56;

            btnBaglan = UiYardimci.IkonButon("⚡", "Bağlan", Tema.Vurgu, 200);
            btnBaglan.ForeColor = Tema.ArkaPlan;
            btnBaglan.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            btnBaglan.Location = new Point(36, y);
            btnBaglan.Click += (_, _) => BaglantiDene();
            pnl.Controls.Add(btnBaglan);

            var btnCikis = UiYardimci.ModernButon("✖  Çıkış", Tema.PanelAcik, 120);
            btnCikis.Location = new Point(246, y);
            btnCikis.ForeColor = Tema.Hata;
            btnCikis.Click += (_, _) => Application.Exit();
            pnl.Controls.Add(btnCikis);

            this.Controls.Add(pnl);
            this.Controls.Add(pnlUst);
        }

        private async void BaglantiDene()
        {
            lblDurum.ForeColor = Tema.MetinGri;
            lblDurum.Text      = "⏳  Bağlantı deneniyor...";
            pnlDurum.BackColor = Tema.PanelAcik;
            btnBaglan.Enabled  = false;
            Application.DoEvents();

            BaglantiAyari.ConnectionString =
                $"Server={txtServer.Text.Trim()};Database={txtDatabase.Text.Trim()};" +
                "Trusted_Connection=True;TrustServerCertificate=True;";

            var (basarili, hataMsg) = await Task.Run(() => BaglantiAyari.BaglantiTest());

            if (basarili)
            {
                lblDurum.ForeColor = Tema.Basari;
                lblDurum.Text      = "✔  Bağlantı başarılı – tablolar kontrol ediliyor...";
                pnlDurum.BackColor = Color.FromArgb(0, 40, 25);
                Application.DoEvents();

                try
                {
                    await Task.Run(() => ServisKatmani.VeritabaniniHazirla());

                    // Tabloların gerçekten oluştuğunu tekrar kontrol et
                    bool tablolarOk = await Task.Run(() =>
                    {
                        try
                        {
                            using var ctx = new AppDbContext();
                            ctx.Musteriler.Count();
                            ctx.Araclar.Count();
                            ctx.ServisIslemleri.Count();
                            return true;
                        }
                        catch { return false; }
                    });

                    if (tablolarOk)
                    {
                        lblDurum.Text = "✔  Veritabanı hazır – giriş yapılıyor...";
                        Application.DoEvents();
                        await Task.Delay(300);
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        lblDurum.ForeColor = Tema.Hata;
                        lblDurum.Text      = "✖  Tablolar oluşturulamadı. Lütfen SQL Server izinlerini kontrol edin.";
                        pnlDurum.BackColor = Color.FromArgb(50, 0, 0);
                    }
                }
                catch (Exception ex)
                {
                    lblDurum.ForeColor = Tema.Hata;
                    lblDurum.Text      = $"✖  Tablo hatası: {ex.Message}";
                    pnlDurum.BackColor = Color.FromArgb(50, 0, 0);
                }
            }
            else
            {
                lblDurum.ForeColor = Tema.Hata;
                lblDurum.Text      = $"✖  {hataMsg}";
                pnlDurum.BackColor = Color.FromArgb(50, 0, 0);
            }
            btnBaglan.Enabled = true;
        }
    }
}
