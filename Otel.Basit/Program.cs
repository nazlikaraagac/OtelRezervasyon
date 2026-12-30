using System.IO;
using DevExpress.LookAndFeel;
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
        WindowsFormsSettings.SetAccentColor(Color.FromArgb(20, 184, 166));
        UserLookAndFeel.Default.SetSkinStyle(SkinSvgPalette.WXI.Darkness);

        var dosya = Path.Combine(AppContext.BaseDirectory, "otel.db");
        using var depo = new SqliteDeposu(dosya);
        Application.Run(new AnaForm(new RezervasyonServisi(depo)));
    }
}
