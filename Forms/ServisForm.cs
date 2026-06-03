using AutoServisPro.Data;
using AutoServisPro.Helpers;
using AutoServisPro.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoServisPro.Forms
{
    public class ServisForm : Form
    {
        private ComboBox       cmbArac     = null!;
        private ComboBox       cmbIslem    = null!;
        private TextBox        txtAciklama = null!;
        private TextBox        txtTeknik   = null!;
        private ComboBox       cmbDurum    = null!;
        private NumericUpDown  nudIscilik  = null!;
        private NumericUpDown  nudParca    = null!;
        private NumericUpDown  nudGirisKm  = null!;
        private NumericUpDown  nudCikisKm  = null!;
        private DateTimePicker dtpCikis    = null!;
        private CheckBox       chkCikis    = null!;
        private Label          lblToplam   = null!;
        private NumericUpDown  nudMalzeme  = null!;

        private readonly ServisIslemi? _servis;
        private bool DuzenleModu => _servis != null;

        public ServisForm(ServisIslemi? servis)
        {
            _servis = servis;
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
            cmbArac.Focus();
        }

        private void FormAyarla()
        {
            this.Text            = DuzenleModu ? "Servis Güncelle" : "Yeni Servis İşlemi";
            this.Size            = new Size(580, 800);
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
                using var b = new SolidBrush(Tema.Basari);
                e.Graphics.FillRectangle(b, 0, pnlBaslik.Height - 2, pnlBaslik.Width, 2);
            };
            pnlBaslik.Controls.Add(new Label
            {
                Text      = DuzenleModu ? "  ✏  Servis Güncelle" : "  ⚙  Yeni Servis İşlemi",
                Font      = Tema.AltBaslikFont, ForeColor = Tema.MetinBeyaz,
                Dock      = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            });

            var pnlAlt = new Panel
            {
                Dock = DockStyle.Bottom, Height = 64,
                BackColor = Tema.Panel, Padding = new Padding(30, 12, 30, 12)
            };
            var btnKaydet = UiYardimci.IkonButon("💾", "Kaydet", Tema.Basari, 150);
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
                Width = 480,
                Location = new Point(30, 20)
            };

            int y = 0;
            int w = 480;
            int cw = (w - 16) / 2;

            var lblArac = UiYardimci.Lbl("ARAÇ * (plaka / marka / model)");
            lblArac.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblArac);
            y += 22;

            cmbArac = new ComboBox
            {
                Location = new Point(0, y), Width = w, Height = 34,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Tema.GovdeFont, DisplayMember = "TamAdi"
            };
            try { cmbArac.DataSource = ServisKatmani.TumAraclar(); } catch { }
            if (DuzenleModu) cmbArac.Enabled = false;
            pnlIcerik.Controls.Add(cmbArac);
            y += 50;

            var lblIslem = UiYardimci.Lbl("İŞLEM TÜRÜ *");
            lblIslem.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblIslem);
            y += 22;

            cmbIslem = new ComboBox
            {
                Location = new Point(0, y), Width = w, Height = 34,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Tema.GovdeFont
            };
            cmbIslem.Items.AddRange(new[]
            {
                "Yağ Değişimi","Fren Bakımı","Lastik Değişimi","Akü Değişimi",
                "Kaporta / Boya","Elektrik Arızası","Motor Bakımı",
                "Periyodik Bakım","Klima Bakımı","Şanzıman Bakımı","Diğer"
            });
            cmbIslem.SelectedIndex = 0;
            pnlIcerik.Controls.Add(cmbIslem);
            y += 50;

            var lblAciklama = UiYardimci.Lbl("AÇIKLAMA / NOTLAR");
            lblAciklama.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblAciklama);
            y += 22;

            txtAciklama = new TextBox
            {
                Location = new Point(0, y), Width = w, Height = 60,
                Multiline = true, ScrollBars = ScrollBars.Vertical,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle, Font = Tema.GovdeFont,
            };
            pnlIcerik.Controls.Add(txtAciklama);
            y += 76;

            var lblTeknik = UiYardimci.Lbl("TEKNİSYEN");
            lblTeknik.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblTeknik);
            var lblDurum = UiYardimci.Lbl("DURUM");
            lblDurum.Location = new Point(cw + 16, y);
            pnlIcerik.Controls.Add(lblDurum);
            y += 22;

            txtTeknik = new TextBox
            {
                Location = new Point(0, y), Width = cw, Height = 34,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle, Font = Tema.GovdeFont
            };
            pnlIcerik.Controls.Add(txtTeknik);
            cmbDurum = new ComboBox
            {
                Location = new Point(cw + 16, y), Width = cw, Height = 34,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Tema.GovdeFont
            };
            foreach (ServisDurumu d in Enum.GetValues<ServisDurumu>()) cmbDurum.Items.Add(d);
            cmbDurum.SelectedIndex = 0;
            pnlIcerik.Controls.Add(cmbDurum);
            y += 50;

            var lblIscilik = UiYardimci.Lbl("İŞÇİLİK ÜCRETİ (₺)");
            lblIscilik.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblIscilik);
            var lblParca = UiYardimci.Lbl("PARÇA ÜCRETİ (₺)");
            lblParca.Location = new Point(cw + 16, y);
            pnlIcerik.Controls.Add(lblParca);
            y += 22;

            nudIscilik = new NumericUpDown
            {
                Location = new Point(0, y), Width = cw, Height = 34,
                Maximum = 500000, Increment = 50, ThousandsSeparator = true,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle, Font = Tema.GovdeFont
            };
            nudIscilik.ValueChanged += (_, _) => ToplamGuncelle();
            pnlIcerik.Controls.Add(nudIscilik);

            nudParca = new NumericUpDown
            {
                Location = new Point(cw + 16, y), Width = cw, Height = 34,
                Maximum = 2000000, Increment = 50, ThousandsSeparator = true,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle, Font = Tema.GovdeFont
            };
            nudParca.ValueChanged += (_, _) => ToplamGuncelle();
            pnlIcerik.Controls.Add(nudParca);
            y += 50;

            var lblMalzeme = UiYardimci.Lbl("MALZEME GİDERİ / MALİYET (₺)");
            lblMalzeme.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblMalzeme);
            y += 22;

            nudMalzeme = new NumericUpDown
            {
                Location = new Point(0, y), Width = cw, Height = 34,
                Maximum = 2000000, Increment = 50, ThousandsSeparator = true,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle, Font = Tema.GovdeFont
            };
            nudMalzeme.ValueChanged += (_, _) => ToplamGuncelle();
            pnlIcerik.Controls.Add(nudMalzeme);

            var lblMalzemeAcik = new Label
            {
                Text = "ℹ  Harcanan parça/malzeme maliyeti (gelirden düşülür)",
                Location = new Point(cw + 16, y + 8), AutoSize = true,
                Font = Tema.KucukFont, ForeColor = Tema.MetinKoyu, BackColor = Color.Transparent
            };
            pnlIcerik.Controls.Add(lblMalzemeAcik);
            y += 50;

            lblToplam = new Label
            {
                Text = "TOPLAM:  0 ₺", Location = new Point(0, y),
                AutoSize = true, Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Tema.Basari, BackColor = Color.Transparent
            };
            pnlIcerik.Controls.Add(lblToplam);
            y += 40;

            var lblGirisKm = UiYardimci.Lbl("GİRİŞ KM");
            lblGirisKm.Location = new Point(0, y);
            pnlIcerik.Controls.Add(lblGirisKm);
            var lblCikisKm = UiYardimci.Lbl("ÇIKIŞ KM");
            lblCikisKm.Location = new Point(cw + 16, y);
            pnlIcerik.Controls.Add(lblCikisKm);
            y += 22;

            nudGirisKm = new NumericUpDown
            {
                Location = new Point(0, y), Width = cw, Height = 34,
                Maximum = 9999999, Increment = 1000, ThousandsSeparator = true,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle, Font = Tema.GovdeFont
            };
            pnlIcerik.Controls.Add(nudGirisKm);

            nudCikisKm = new NumericUpDown
            {
                Location = new Point(cw + 16, y), Width = cw, Height = 34,
                Maximum = 9999999, Increment = 1000, ThousandsSeparator = true,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                BorderStyle = BorderStyle.FixedSingle, Font = Tema.GovdeFont
            };
            pnlIcerik.Controls.Add(nudCikisKm);
            y += 50;

            chkCikis = new CheckBox
            {
                Text = "Çıkış tarihi belirt", Location = new Point(0, y),
                ForeColor = Tema.MetinGri, BackColor = Color.Transparent,
                Font = Tema.GovdeFont, AutoSize = true
            };
            pnlIcerik.Controls.Add(chkCikis);
            y += 34;

            dtpCikis = new DateTimePicker
            {
                Location = new Point(0, y), Width = w, Height = 34,
                Format = DateTimePickerFormat.Short,
                BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
                Enabled = false, Font = Tema.GovdeFont
            };
            pnlIcerik.Controls.Add(dtpCikis);
            chkCikis.CheckedChanged += (_, _) => dtpCikis.Enabled = chkCikis.Checked;
            y += 46;

            pnlIcerik.Height = y + 20;
            pnlIcerik.Width = w;

            pnlGovde.Controls.Add(pnlIcerik);
            pnlGovde.AutoScrollMinSize = new Size(pnlIcerik.Width + 60, pnlIcerik.Height + 40);

            this.Controls.Add(pnlGovde);
            this.Controls.Add(pnlBaslik);
            this.Controls.Add(pnlAlt);
        }

        private void ToplamGuncelle()
        {
            decimal gelir = nudIscilik.Value + nudParca.Value;
            decimal gider = nudMalzeme?.Value ?? 0;
            decimal kar   = gelir - gider;
            string karStr = kar >= 0
                ? $"  |  KAR: +{UiYardimci.Para(kar)}"
                : $"  |  ZARAR: {UiYardimci.Para(kar)}";
            lblToplam.Text = $"TOPLAM: {UiYardimci.Para(gelir)}{karStr}";
            lblToplam.ForeColor = kar >= 0 ? Tema.Basari : Tema.Hata;
        }

        private void Doldur()
        {
            var s = _servis!;

            // DÜZELTME: cmbArac - DataSource bağlı ComboBox'ta SelectedItem kullan
            if (cmbArac.DataSource is List<Arac> aracListesi)
            {
                var seciliArac = aracListesi.FirstOrDefault(a => a.Id == s.AracId);
                if (seciliArac != null)
                {
                    cmbArac.SelectedItem = seciliArac;
                }
            }

            // DÜZELTME: cmbIslem - Items listesi, SelectedItem kullan
            var islemIndex = cmbIslem.Items.IndexOf(s.IslemTuru);
            if (islemIndex >= 0)
            {
                cmbIslem.SelectedIndex = islemIndex;
            }
            else
            {
                cmbIslem.Items.Add(s.IslemTuru);
                cmbIslem.SelectedItem = s.IslemTuru;
            }

            txtAciklama.Text      = s.Aciklama;
            txtTeknik.Text        = s.Teknisyen;

            // DÜZELTME: cmbDurum - Enum değerini SelectedItem olarak ata
            cmbDurum.SelectedItem = s.Durum;

            nudIscilik.Value      = s.IscilikUcreti;
            nudParca.Value        = s.ParcaUcreti;
            nudGirisKm.Value      = s.GirisKm;
            nudCikisKm.Value      = s.CikisKm;
            nudMalzeme.Value = Math.Max(0, Math.Min(nudMalzeme.Maximum, s.MalzemeGideri));
            if (s.CikisTarihi.HasValue) { chkCikis.Checked = true; dtpCikis.Value = s.CikisTarihi.Value; }
            ToplamGuncelle();
        }

        private void Kaydet(object? s, EventArgs e)
        {
            if (cmbArac.SelectedItem is not Arac arac) { UiYardimci.Hata("Araç seçin."); return; }
            try
            {
                if (DuzenleModu)
                {
                    _servis!.IslemTuru    = cmbIslem.Text;
                    _servis.Aciklama      = txtAciklama.Text.Trim();
                    _servis.Teknisyen     = txtTeknik.Text.Trim();
                    _servis.Durum         = (ServisDurumu)cmbDurum.SelectedItem!;
                    _servis.IscilikUcreti = nudIscilik.Value;
                    _servis.ParcaUcreti   = nudParca.Value;
                    _servis.GirisKm       = (int)nudGirisKm.Value;
                    _servis.CikisKm       = (int)nudCikisKm.Value;
                    _servis.MalzemeGideri = nudMalzeme.Value;
                    _servis.CikisTarihi   = chkCikis.Checked ? dtpCikis.Value : null;
                    ServisKatmani.ServisGuncelle(_servis);
                }
                else
                {
                    ServisKatmani.ServisEkle(new ServisIslemi
                    {
                        AracId = arac.Id, IslemTuru = cmbIslem.Text,
                        Aciklama = txtAciklama.Text.Trim(), Teknisyen = txtTeknik.Text.Trim(),
                        Durum = (ServisDurumu)cmbDurum.SelectedItem!,
                        IscilikUcreti = nudIscilik.Value, ParcaUcreti = nudParca.Value,
                        GirisKm = (int)nudGirisKm.Value, CikisKm = (int)nudCikisKm.Value,
                        MalzemeGideri = nudMalzeme.Value,
                        CikisTarihi = chkCikis.Checked ? dtpCikis.Value : null
                    });
                }
                DialogResult = DialogResult.OK; Close();
            }
            catch (DbUpdateException dbEx)
            {
                var inner = dbEx.InnerException?.Message ?? dbEx.Message;
                if (inner.Contains("Invalid column"))
                    UiYardimci.Hata("Veritabanı şeması güncel değil. Lütfen veritabanını yeniden oluşturun veya migration uygulayın.\n\n" + inner);
                else
                    UiYardimci.Hata("Kayıt hatası (DB): " + inner);
            }
            catch (Exception ex) { UiYardimci.Hata("Kayıt hatası: " + ex.Message); }
        }
    }
}
