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
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        var dosya = Path.Combine(AppContext.BaseDirectory, "otel.db");
        using var depo = new SqliteDeposu(dosya);
        Application.Run(new AnaForm(new RezervasyonServisi(depo)));
    }
}
