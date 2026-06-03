using System.Runtime.InteropServices;
using AutoServisPro.Models;

namespace AutoServisPro.Helpers
{
    public static class Tema
    {
        public static readonly Color ArkaPlan     = Color.FromArgb(8,   10,  18);
        public static readonly Color Panel        = Color.FromArgb(14,  17,  28);
        public static readonly Color PanelAcik    = Color.FromArgb(22,  26,  42);
        public static readonly Color PanelCam     = Color.FromArgb(28,  33,  52);
        public static readonly Color Kenarlik     = Color.FromArgb(42,  50,  76);
        public static readonly Color KenarlikIce  = Color.FromArgb(60,  72, 108);
        public static readonly Color Vurgu        = Color.FromArgb(0,   210, 255);
        public static readonly Color VurguKoyu    = Color.FromArgb(0,   140, 180);
        public static readonly Color VurguGlow    = Color.FromArgb(20,   60,  90);
        public static readonly Color Basari       = Color.FromArgb(0,   220, 130);
        public static readonly Color Uyari        = Color.FromArgb(255, 185,   0);
        public static readonly Color Hata         = Color.FromArgb(255,  70,  90);
        public static readonly Color Bilgi        = Color.FromArgb(80,  160, 255);
        public static readonly Color Mor          = Color.FromArgb(160,  80, 255);
        public static readonly Color MetinBeyaz   = Color.FromArgb(230, 238, 255);
        public static readonly Color MetinGri     = Color.FromArgb(120, 140, 185);
        public static readonly Color MetinKoyu    = Color.FromArgb(55,   68, 100);

        public static readonly Font LogoFont      = new Font("Segoe UI", 15f, FontStyle.Bold);
        public static readonly Font BaslikFont    = new Font("Segoe UI", 22f, FontStyle.Bold);
        public static readonly Font AltBaslikFont = new Font("Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font KartSayiFont  = new Font("Segoe UI", 28f, FontStyle.Bold);
        public static readonly Font GovdeFont     = new Font("Segoe UI",  9.5f);
        public static readonly Font KucukFont     = new Font("Segoe UI",  8.5f);
        public static readonly Font BoldFont      = new Font("Segoe UI",  9.5f, FontStyle.Bold);
        public static readonly Font MonoFont      = new Font("Consolas",  11f,  FontStyle.Bold);

        public static Color DurumRengi(ServisDurumu d) => d switch
        {
            ServisDurumu.Bekliyor     => Bilgi,
            ServisDurumu.Devam_Ediyor => Uyari,
            ServisDurumu.Tamamlandi   => Basari,
            ServisDurumu.Iptal        => Hata,
            _                         => MetinGri
        };

        public static string DurumMetni(ServisDurumu d) => d switch
        {
            ServisDurumu.Bekliyor     => "⏳ Bekliyor",
            ServisDurumu.Devam_Ediyor => "⚙ Devam Ediyor",
            ServisDurumu.Tamamlandi   => "✔ Tamamlandı",
            ServisDurumu.Iptal        => "✖ İptal",
            _                         => "?"
        };
    }

    public static class UiYardimci
    {
        private enum DWMWINDOWATTRIBUTE { DWMWA_WINDOW_CORNER_PREFERENCE = 33 }
        private enum DWM_WINDOW_CORNER_PREFERENCE { DWMWCP_DEFAULT = 0, DWMWCP_DONOTROUND = 1, DWMWCP_ROUND = 2, DWMWCP_ROUNDSMALL = 3 }

        [DllImport("dwmapi.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        private static extern void DwmSetWindowAttribute(IntPtr hwnd, DWMWINDOWATTRIBUTE attr, ref int pvAttribute, uint cbAttribute);

        public static void FormKoseleriniYuvarla(Form form)
        {
            try
            {
                int preference = (int)DWM_WINDOW_CORNER_PREFERENCE.DWMWCP_ROUND;
                DwmSetWindowAttribute(form.Handle, DWMWINDOWATTRIBUTE.DWMWA_WINDOW_CORNER_PREFERENCE,
                    ref preference, sizeof(int));
            }
            catch { }
        }

        public static void FocusGlowBagla(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                switch (ctrl)
                {
                    case TextBox txt:
                        txt.Enter += (s, _) => txt.BackColor = Tema.VurguGlow;
                        txt.Leave += (s, _) => txt.BackColor = Tema.PanelAcik;
                        break;
                    case ComboBox cmb:
                        cmb.Enter += (s, _) => cmb.BackColor = Color.FromArgb(18, 52, 72);
                        cmb.Leave += (s, _) => cmb.BackColor = Tema.PanelAcik;
                        break;
                }
                if (ctrl.HasChildren) FocusGlowBagla(ctrl);
            }
        }

        public static void FormFadeIn(Form form)
        {
            form.Opacity = 0;
            var t = new System.Windows.Forms.Timer { Interval = 14 };
            t.Tick += (_, _) =>
            {
                if (form.Opacity >= 1.0) { form.Opacity = 1.0; t.Stop(); t.Dispose(); return; }
                form.Opacity += 0.07;
            };
            t.Start();
        }

        private static readonly Color _hoverRenk = Color.FromArgb(38, 46, 72);
        private static readonly Color _satirTek  = Tema.Panel;
        private static readonly Color _satirCift = Color.FromArgb(18, 22, 36);

        public static void GridTemala(DataGridView g)
        {
            g.BackgroundColor           = Tema.ArkaPlan;
            g.GridColor                 = Tema.Kenarlik;
            g.BorderStyle               = BorderStyle.None;
            g.CellBorderStyle           = DataGridViewCellBorderStyle.None;
            g.RowHeadersVisible         = false;
            g.AutoSizeColumnsMode       = DataGridViewAutoSizeColumnsMode.Fill;
            g.SelectionMode             = DataGridViewSelectionMode.FullRowSelect;
            g.MultiSelect               = false;
            g.ReadOnly                  = true;
            g.AllowUserToAddRows        = false;
            g.AllowUserToDeleteRows     = false;
            g.RowTemplate.Height        = 44;
            g.Font                      = Tema.GovdeFont;
            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersDefaultCellStyle.BackColor          = Color.FromArgb(12, 15, 26);
            g.ColumnHeadersDefaultCellStyle.ForeColor          = Tema.Vurgu;
            g.ColumnHeadersDefaultCellStyle.Font               = Tema.BoldFont;
            g.ColumnHeadersDefaultCellStyle.Padding            = new Padding(12, 0, 0, 0);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(12, 15, 26);
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Tema.Vurgu;
            g.ColumnHeadersHeight                              = 46;
            g.ColumnHeadersBorderStyle                         = DataGridViewHeaderBorderStyle.None;

            g.DefaultCellStyle.BackColor          = Tema.Panel;
            g.DefaultCellStyle.ForeColor          = Tema.MetinBeyaz;
            g.DefaultCellStyle.SelectionBackColor = Tema.VurguGlow;
            g.DefaultCellStyle.SelectionForeColor = Tema.Vurgu;
            g.DefaultCellStyle.Padding            = new Padding(12, 0, 0, 0);
            g.AlternatingRowsDefaultCellStyle.BackColor = _satirCift;

            int hoverSatir = -1;
            g.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex == hoverSatir) return;
                hoverSatir = e.RowIndex;
                var row = g.Rows[e.RowIndex];
                if (!row.Selected)
                    foreach (DataGridViewCell cell in row.Cells)
                        cell.Style.BackColor = _hoverRenk;
            };
            g.CellMouseLeave += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var row = g.Rows[e.RowIndex];
                if (!row.Selected)
                {
                    Color orijinal = e.RowIndex % 2 == 0 ? _satirTek : _satirCift;
                    foreach (DataGridViewCell cell in row.Cells)
                        cell.Style.BackColor = orijinal;
                }
                if (e.RowIndex == hoverSatir) hoverSatir = -1;
            };
            g.SelectionChanged += (s, e) =>
            {
                foreach (DataGridViewRow row in g.Rows)
                {
                    if (row.Index == hoverSatir) continue;
                    Color orijinal = row.Index % 2 == 0 ? _satirTek : _satirCift;
                    foreach (DataGridViewCell cell in row.Cells)
                        cell.Style.BackColor = orijinal;
                }
            };
        }

        public static Button ModernButon(string metin, Color arkaRenk, int genislik = 150, int yukseklik = 42)
        {
            var btn = new Button
            {
                Text = metin, Width = genislik, Height = yukseklik,
                FlatStyle = FlatStyle.Flat, Font = Tema.BoldFont,
                ForeColor = arkaRenk == Tema.PanelAcik ? Tema.MetinGri : Color.White,
                BackColor = arkaRenk, Cursor = Cursors.Hand,
            };
            btn.FlatAppearance.BorderColor = ControlPaint.Light(arkaRenk, 0.15f);
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(arkaRenk, 0.1f);
            return btn;
        }

        public static Button IkonButon(string ikon, string metin, Color renk, int genislik = 150) =>
            ModernButon($"  {ikon}  {metin}", renk, genislik);

        public static TextBox ModernTxt(int width = 400) => new TextBox
        {
            Width = width, Height = 36, BackColor = Tema.PanelAcik,
            ForeColor = Tema.MetinBeyaz, BorderStyle = BorderStyle.FixedSingle, Font = Tema.GovdeFont,
        };

        public static ComboBox ModernCombo(int width = 400) => new ComboBox
        {
            Width = width, BackColor = Tema.PanelAcik, ForeColor = Tema.MetinBeyaz,
            FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList, Font = Tema.GovdeFont,
        };

        public static Label Lbl(string metin, bool baslik = false, Color? renk = null) => new Label
        {
            Text = metin, ForeColor = renk ?? (baslik ? Tema.Vurgu : Tema.MetinGri),
            Font = baslik ? Tema.BoldFont : Tema.KucukFont, AutoSize = true, BackColor = Color.Transparent,
        };

        public static string Para(decimal t) => t.ToString("N0") + " ₺";

        public static bool SilmeOnay(string ad) =>
            MessageBox.Show($"'{ad}'\nsilinsin mi? Bu işlem geri alınamaz.",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        public static void Hata(string m) =>
            MessageBox.Show(m, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Bilgi(string m) =>
            MessageBox.Show(m, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static Panel KaydirilabilirGovde(Padding? padding = null) => new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Tema.ArkaPlan,
            Padding = padding ?? new Padding(24, 12, 24, 12),
        };

        public static void KaydirilabilirGovdeTamamla(Panel govde, Panel icerik, int ekstraYukseklik = 16)
        {
            icerik.Location = Point.Empty;
            govde.Controls.Add(icerik);
            govde.AutoScrollMinSize = new Size(icerik.Width, icerik.Height + ekstraYukseklik);
            govde.HorizontalScroll.Visible = false;
        }

        public static void FormIceriginiBasaAl(Panel govde, Control ilkAlan)
        {
            govde.AutoScrollPosition = new Point(0, 0);
            govde.ScrollControlIntoView(ilkAlan);
        }
    }
}
