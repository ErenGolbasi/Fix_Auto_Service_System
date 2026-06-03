using AutoServisPro.Data;
using AutoServisPro.Helpers;
using AutoServisPro.Models;

namespace AutoServisPro.Forms
{
    public class MusteriForm : Form
    {
        private TextBox txtAd    = null!;
        private TextBox txtSoyad = null!;
        private TextBox txtTel   = null!;
        private TextBox txtEmail = null!;
        private TextBox txtAdres = null!;

        private readonly Musteri? _musteri;
        private bool DuzenleModu => _musteri != null;

        public MusteriForm(Musteri? musteri)
        {
            _musteri = musteri;
            FormAyarla();
            IcerikOlustur();
            if (DuzenleModu) Doldur();
            this.Shown += Form_Shown;
        }

        private void Form_Shown(object? sender, EventArgs e)
        {
            UiYardimci.FormKoseleriniYuvarla(this);
            UiYardimci.FormFadeIn(this);
            UiYardimci.FocusGlowBagla(this);
            txtAd.Focus();
        }

        private void FormAyarla()
        {
            this.Text            = DuzenleModu ? "Müşteri Düzenle" : "Yeni Müşteri";
            this.Size            = new Size(520, 680);
            this.BackColor       = Tema.ArkaPlan;
            this.ForeColor       = Tema.MetinBeyaz;
            this.Font            = Tema.GovdeFont;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.DoubleBuffered  = true;
        }

        private void IcerikOlustur()
        {
            var pnlBaslik = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Tema.Panel };
            pnlBaslik.Paint += (s, e) =>
            {
                using var b = new SolidBrush(Tema.Vurgu);
                e.Graphics.FillRectangle(b, 0, pnlBaslik.Height - 2, pnlBaslik.Width, 2);
            };
            pnlBaslik.Controls.Add(new Label
            {
                Text = DuzenleModu ? "  ✏  Müşteri Düzenle" : "  ✚  Yeni Müşteri Ekle",
                Font = Tema.AltBaslikFont, ForeColor = Tema.MetinBeyaz,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            });

            var pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom, Height = 64,
                BackColor = Tema.Panel, Padding = new Padding(30, 12, 30, 12)
            };
            var btnKaydet = UiYardimci.IkonButon("💾", "Kaydet", Tema.Vurgu, 150);
            btnKaydet.ForeColor = Tema.ArkaPlan;
            btnKaydet.Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnKaydet.Location  = new Point(30, 12);
            btnKaydet.Click    += Kaydet;
            pnlAlt.Controls.Add(btnKaydet);

            var btnIptal = UiYardimci.ModernButon("İptal", Tema.PanelAcik, 110);
            btnIptal.Location = new Point(190, 12);
            btnIptal.Click   += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            pnlAlt.Controls.Add(btnIptal);

            var pnlGovde = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Tema.ArkaPlan,
                AutoScroll = true,
                Padding = new Padding(30, 20, 30, 20)
            };

            var pnlIcerik = new Panel
            {
                BackColor = Tema.ArkaPlan,
                Width = 420,
                Location = new Point(30, 20)
            };

            int y = 0;
            int w = 420;

            var lblAd = UiYardimci.Lbl("AD *");
            lblAd.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblAd);
            y += 22;

            txtAd = UiYardimci.ModernTxt(w);
            txtAd.Location = new Point(0, y);
            pnlIcerik.Controls.Add(txtAd);
            y += 46;

            var lblSoyad = UiYardimci.Lbl("SOYAD *");
            lblSoyad.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblSoyad);
            y += 22;

            txtSoyad = UiYardimci.ModernTxt(w);
            txtSoyad.Location = new Point(0, y);
            pnlIcerik.Controls.Add(txtSoyad);
            y += 46;

            var lblTel = UiYardimci.Lbl("TELEFON");
            lblTel.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblTel);
            y += 22;

            txtTel = UiYardimci.ModernTxt(w);
            txtTel.Location = new Point(0, y);
            pnlIcerik.Controls.Add(txtTel);
            y += 46;

            var lblEmail = UiYardimci.Lbl("E-POSTA");
            lblEmail.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblEmail);
            y += 22;

            txtEmail = UiYardimci.ModernTxt(w);
            txtEmail.Location = new Point(0, y);
            pnlIcerik.Controls.Add(txtEmail);
            y += 46;

            var lblAdres = UiYardimci.Lbl("ADRES");
            lblAdres.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblAdres);
            y += 22;

            txtAdres = UiYardimci.ModernTxt(w);
            txtAdres.Location = new Point(0, y);
            txtAdres.Multiline = true;
            txtAdres.Height = 72;
            txtAdres.ScrollBars = ScrollBars.Vertical;
            pnlIcerik.Controls.Add(txtAdres);
            y += 82;

            pnlIcerik.Height = y + 20;
            pnlIcerik.Width = w;

            pnlGovde.Controls.Add(pnlIcerik);
            pnlGovde.AutoScrollMinSize = new Size(pnlIcerik.Width + 60, pnlIcerik.Height + 40);

            this.Controls.Add(pnlGovde);
            this.Controls.Add(pnlBaslik);
            this.Controls.Add(pnlAlt);
        }

        private void Doldur()
        {
            txtAd.Text    = _musteri!.Ad;
            txtSoyad.Text = _musteri.Soyad;
            txtTel.Text   = _musteri.Telefon;
            txtEmail.Text = _musteri.Email;
            txtAdres.Text = _musteri.Adres;
        }

        private void Kaydet(object? s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))    { UiYardimci.Hata("Ad boş olamaz.");    return; }
            if (string.IsNullOrWhiteSpace(txtSoyad.Text)) { UiYardimci.Hata("Soyad boş olamaz."); return; }
            try
            {
                if (DuzenleModu)
                {
                    _musteri!.Ad = txtAd.Text.Trim(); _musteri.Soyad = txtSoyad.Text.Trim();
                    _musteri.Telefon = txtTel.Text.Trim(); _musteri.Email = txtEmail.Text.Trim();
                    _musteri.Adres   = txtAdres.Text.Trim();
                    ServisKatmani.MusteriGuncelle(_musteri);
                }
                else
                {
                    ServisKatmani.MusteriEkle(new Musteri
                    {
                        Ad = txtAd.Text.Trim(), Soyad = txtSoyad.Text.Trim(),
                        Telefon = txtTel.Text.Trim(), Email = txtEmail.Text.Trim(),
                        Adres = txtAdres.Text.Trim()
                    });
                }
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { UiYardimci.Hata("Kayıt hatası: " + ex.Message); }
        }
    }
}
