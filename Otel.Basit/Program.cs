using System.IO;
using Otel.Core;
using Otel.Data;

namespace Otel.Basit;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var dosya = Path.Combine(AppContext.BaseDirectory, "otel.db");
        using var depo = new SqliteDeposu(dosya);
        Application.Run(new AnaForm(new RezervasyonServisi(depo)));
    }
}
