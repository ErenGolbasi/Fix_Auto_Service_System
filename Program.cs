using AutoServisPro.Forms;

Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);

var baglantiForm = new BaglantiForm();
if (baglantiForm.ShowDialog() != DialogResult.OK)
    return;

Application.Run(new AnaForm());
