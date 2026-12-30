using System.IO;
using DevExpress.XtraEditors;
using Otel.Core;
using Otel.Data;

namespace Otel.Basit;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.LoadApplicationSettings();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.5f);
        Tema.TemaUygula(koyuMod: false);

        var dosya = Path.Combine(AppContext.BaseDirectory, "otel.db");
        using var depo = new SqliteDeposu(dosya);
        var servis = new RezervasyonServisi(depo);

        var aktifSayfa = 0;
        while (true)
        {
            using var form = new AnaForm(servis, aktifSayfa);
            Application.Run(form);
            if (!form.TemaDegisimIstegi) break;
            aktifSayfa = form.AktifSayfaIndeksi;
        }
    }
}
