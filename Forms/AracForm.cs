using AutoServisPro.Data;
using AutoServisPro.Helpers;
using AutoServisPro.Models;

namespace AutoServisPro.Forms
{
    public class AracForm : Form
    {
        private TextBox       txtPlaka   = null!;
        private TextBox       txtMarka   = null!;
        private TextBox       txtModel   = null!;
        private NumericUpDown nudYil     = null!;
        private TextBox       txtRenk    = null!;
        private ComboBox      cmbYakit   = null!;
        private TextBox       txtVin     = null!;
        private NumericUpDown nudKm      = null!;
        private ComboBox      cmbMusteri = null!;

        private readonly Arac? _arac;
        private bool DuzenleModu => _arac != null;

        public AracForm(Arac? arac)
        {
            _arac = arac;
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
            txtPlaka.Focus();
        }

        private void FormAyarla()
        {
            this.Text            = DuzenleModu ? "Araç Düzenle" : "Yeni Araç";
            this.Size            = new Size(520, 720);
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
                using var b = new SolidBrush(Tema.Uyari);
                e.Graphics.FillRectangle(b, 0, pnlBaslik.Height - 2, pnlBaslik.Width, 2);
            };
            pnlBaslik.Controls.Add(new Label
            {
                Text      = DuzenleModu ? "  ✏  Araç Düzenle" : "  🚗  Yeni Araç Ekle",
                Font      = Tema.AltBaslikFont, ForeColor = Tema.MetinBeyaz,
                Dock      = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            });

            var pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom, Height = 64,
                BackColor = Tema.Panel, Padding = new Padding(30, 12, 30, 12)
            };
            var btnKaydet = UiYardimci.IkonButon("💾", "Kaydet", Tema.Uyari, 150);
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
            int cw = (w - 16) / 2;

            var lblPlaka = UiYardimci.Lbl("PLAKA *");
            lblPlaka.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblPlaka);
            y += 22;

            txtPlaka = UiYardimci.ModernTxt(w);
            txtPlaka.Location = new Point(0, y);
            pnlIcerik.Controls.Add(txtPlaka);
            y += 46;

            var lblMarka = UiYardimci.Lbl("MARKA *");
            lblMarka.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblMarka);
            y += 22;

            txtMarka = UiYardimci.ModernTxt(w);
            txtMarka.Location = new Point(0, y);
            pnlIcerik.Controls.Add(txtMarka);
            y += 46;

            var lblModel = UiYardimci.Lbl("MODEL *");
            lblModel.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblModel);
            y += 22;

            txtModel = UiYardimci.ModernTxt(w);
            txtModel.Location = new Point(0, y);
            pnlIcerik.Controls.Add(txtModel);
            y += 46;

            var lblYil = UiYardimci.Lbl("ÜRETİM YILI *");
            lblYil.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblYil);
            var lblKm = UiYardimci.Lbl("KİLOMETRE");
            lblKm.Location = new Point(cw + 16, y);
            pnlIcerik.Controls.Add(lblKm);
            y += 22;

            nudYil = new NumericUpDown
            {
                Location = new Point(0, y), Width = cw, Height = 34,
                Minimum = 1960, Maximum = DateTime.Now.Year + 1, Value = DateTime.Now.Year,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle, Font = Tema.GovdeFont
            };
            pnlIcerik.Controls.Add(nudYil);

            nudKm = new NumericUpDown
            {
                Location = new Point(cw + 16, y), Width = cw, Height = 34,
                Minimum = 0, Maximum = 9999999, Increment = 1000, ThousandsSeparator = true,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle, Font = Tema.GovdeFont
            };
            pnlIcerik.Controls.Add(nudKm);
            y += 50;

            var lblRenk = UiYardimci.Lbl("RENK");
            lblRenk.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblRenk);
            var lblYakit = UiYardimci.Lbl("YAKIT TÜRÜ");
            lblYakit.Location = new Point(cw + 16, y);
            pnlIcerik.Controls.Add(lblYakit);
            y += 22;

            txtRenk = UiYardimci.ModernTxt(cw);
            txtRenk.Location = new Point(0, y);
            pnlIcerik.Controls.Add(txtRenk);

            cmbYakit = new ComboBox
            {
                Location = new Point(cw + 16, y), Width = cw, Height = 34,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Tema.GovdeFont
            };
            cmbYakit.Items.AddRange(new[] { "Benzin", "Dizel", "LPG", "Elektrik", "Hibrit" });
            cmbYakit.SelectedIndex = 0;
            pnlIcerik.Controls.Add(cmbYakit);
            y += 50;

            var lblVin = UiYardimci.Lbl("VIN / ŞASİ NUMARASI");
            lblVin.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblVin);
            y += 22;

            txtVin = UiYardimci.ModernTxt(w);
            txtVin.Location = new Point(0, y);
            pnlIcerik.Controls.Add(txtVin);
            y += 46;

            var lblMust = UiYardimci.Lbl("MÜŞTERİ *");
            lblMust.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblMust);
            y += 22;

            cmbMusteri = new ComboBox
            {
                Location = new Point(0, y), Width = w, Height = 34,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Tema.GovdeFont, DisplayMember = "TamAd"
            };
            try { cmbMusteri.DataSource = ServisKatmani.TumMusteriler(); } catch { }
            pnlIcerik.Controls.Add(cmbMusteri);
            y += 46;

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
            txtPlaka.Text = _arac!.Plaka;
            txtMarka.Text = _arac.Marka;
            txtModel.Text = _arac.Model;
            nudYil.Value  = _arac.Yil;
            txtRenk.Text  = _arac.Renk;
            txtVin.Text   = _arac.VinNo;
            nudKm.Value = Math.Max(nudKm.Minimum, Math.Min(nudKm.Maximum, _arac.Kilometre));

            string yakit = _arac.YakitTuru ?? "Benzin";
            int yi = -1;
            for (int k = 0; k < cmbYakit.Items.Count; k++)
            {
                if (cmbYakit.Items[k]?.ToString()?.Equals(yakit, StringComparison.OrdinalIgnoreCase) == true)
                { yi = k; break; }
            }
            if (yi < 0) { cmbYakit.Items.Add(yakit); yi = cmbYakit.Items.Count - 1; }
            cmbYakit.SelectedIndex = yi;

            if (cmbMusteri.DataSource is List<Musteri> liste)
            {
                var secili = liste.FirstOrDefault(m => m.Id == _arac.MusteriId);
                if (secili != null) cmbMusteri.SelectedItem = secili;
            }
        }

        private void Kaydet(object? s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaka.Text)) { UiYardimci.Hata("Plaka boş olamaz."); return; }
            if (string.IsNullOrWhiteSpace(txtMarka.Text)) { UiYardimci.Hata("Marka boş olamaz."); return; }
            if (string.IsNullOrWhiteSpace(txtModel.Text)) { UiYardimci.Hata("Model boş olamaz."); return; }
            if (cmbMusteri.SelectedItem is not Musteri m)  { UiYardimci.Hata("Müşteri seçin.");    return; }

            string plaka = txtPlaka.Text.Trim().ToUpper();
            if (ServisKatmani.PlakaVarMi(plaka, _arac?.Id ?? 0)) { UiYardimci.Hata("Bu plaka zaten kayıtlı!"); return; }

            try
            {
                if (DuzenleModu)
                {
                    _arac!.Plaka = plaka; _arac.Marka = txtMarka.Text.Trim();
                    _arac.Model  = txtModel.Text.Trim(); _arac.Yil = (int)nudYil.Value;
                    _arac.Renk   = txtRenk.Text.Trim(); _arac.YakitTuru = cmbYakit.Text;
                    _arac.VinNo  = txtVin.Text.Trim(); _arac.Kilometre = (int)nudKm.Value;
                    _arac.MusteriId = m.Id;
                    ServisKatmani.AracGuncelle(_arac);
                }
                else
                {
                    ServisKatmani.AracEkle(new Arac
                    {
                        Plaka = plaka, Marka = txtMarka.Text.Trim(),
                        Model = txtModel.Text.Trim(), Yil = (int)nudYil.Value,
                        Renk = txtRenk.Text.Trim(), YakitTuru = cmbYakit.Text,
                        VinNo = txtVin.Text.Trim(), Kilometre = (int)nudKm.Value,
                        MusteriId = m.Id
                    });
                }
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { UiYardimci.Hata("Kayıt hatası: " + ex.Message); }
        }
    }
}
