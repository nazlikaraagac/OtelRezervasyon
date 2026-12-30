using Microsoft.EntityFrameworkCore;
using Otel.Core;

namespace Otel.Data;

public sealed class SqliteDeposu : IOtelDeposu, IDisposable
{
    private readonly OtelDbContext _db;

    public SqliteDeposu(string dosyaYolu)
    {
        _db = new OtelDbContext(dosyaYolu);
        _db.Database.EnsureCreated();
        SemayiGuncelle();
        OrnekOdalariEkle();
    }

    public IReadOnlyList<Oda> Odalar() => _db.Odalar.ToList();

    public IReadOnlyList<Misafir> Misafirler() => _db.Misafirler.ToList();

    public IReadOnlyList<Rezervasyon> Rezervasyonlar() =>
        _db.Rezervasyonlar
            .Include(r => r.Oda)
            .Include(r => r.Misafir)
            .Include(r => r.Ekstralar)
            .ToList();

    public void OdaEkle(Oda oda) => _db.Odalar.Add(oda);

    public void OdaSil(Oda oda) => _db.Odalar.Remove(oda);

    public void MisafirEkle(Misafir misafir) => _db.Misafirler.Add(misafir);

    public void MisafirSil(Misafir misafir) => _db.Misafirler.Remove(misafir);

    public void Ekle(Rezervasyon rezervasyon) => _db.Rezervasyonlar.Add(rezervasyon);

    public void Kaydet() => _db.SaveChanges();

    public void Dispose() => _db.Dispose();

    // Eski otel.db dosyaları yeni sütun ve tablolara sorunsuz yükseltilir.
    private void SemayiGuncelle()
    {
        var baglanti = _db.Database.GetDbConnection();
        var acikti = baglanti.State == System.Data.ConnectionState.Open;
        if (!acikti) baglanti.Open();
        try
        {
            var odaSutunlari = TabloSutunlari(baglanti, "Odalar");
            if (odaSutunlari.Count > 0)
            {
                if (!odaSutunlari.Contains("Kat"))
                    _db.Database.ExecuteSqlRaw("ALTER TABLE Odalar ADD COLUMN Kat INTEGER NOT NULL DEFAULT 1;");
                if (!odaSutunlari.Contains("Ozellikler"))
                    _db.Database.ExecuteSqlRaw("ALTER TABLE Odalar ADD COLUMN Ozellikler TEXT NOT NULL DEFAULT '';");
                if (!odaSutunlari.Contains("Durum"))
                    _db.Database.ExecuteSqlRaw("ALTER TABLE Odalar ADD COLUMN Durum INTEGER NOT NULL DEFAULT 0;");
            }

            var misafirSutunlari = TabloSutunlari(baglanti, "Misafir");
            if (misafirSutunlari.Count > 0)
            {
                if (!misafirSutunlari.Contains("Telefon"))
                    _db.Database.ExecuteSqlRaw("ALTER TABLE Misafir ADD COLUMN Telefon TEXT NOT NULL DEFAULT '';");
                if (!misafirSutunlari.Contains("TcKimlik"))
                    _db.Database.ExecuteSqlRaw("ALTER TABLE Misafir ADD COLUMN TcKimlik TEXT NOT NULL DEFAULT '';");
                if (!misafirSutunlari.Contains("Notlar"))
                    _db.Database.ExecuteSqlRaw("ALTER TABLE Misafir ADD COLUMN Notlar TEXT NOT NULL DEFAULT '';");
            }

            var rezSutunlari = TabloSutunlari(baglanti, "Rezervasyonlar");
            if (rezSutunlari.Count > 0 && !rezSutunlari.Contains("Durum"))
            {
                _db.Database.ExecuteSqlRaw("ALTER TABLE Rezervasyonlar ADD COLUMN Durum INTEGER NOT NULL DEFAULT 0;");
                _db.Database.ExecuteSqlRaw("UPDATE Rezervasyonlar SET Durum = 3 WHERE IptalEdildi = 1 AND Durum = 0;");
            }

            _db.Database.ExecuteSqlRaw("""
                CREATE TABLE IF NOT EXISTS EkstraHarcamalar (
                    Id INTEGER NOT NULL CONSTRAINT PK_EkstraHarcamalar PRIMARY KEY AUTOINCREMENT,
                    Aciklama TEXT NOT NULL,
                    Tutar TEXT NOT NULL,
                    Tarih TEXT NOT NULL,
                    RezervasyonId INTEGER NULL,
                    CONSTRAINT FK_EkstraHarcamalar_Rezervasyonlar_RezervasyonId
                        FOREIGN KEY (RezervasyonId) REFERENCES Rezervasyonlar (Id) ON DELETE CASCADE
                );
                """);
        }
        finally
        {
            if (!acikti) baglanti.Close();
        }
    }

    private static HashSet<string> TabloSutunlari(System.Data.Common.DbConnection baglanti, string tablo)
    {
        var mevcut = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var komut = baglanti.CreateCommand();
        komut.CommandText = $"PRAGMA table_info({tablo});";
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
            mevcut.Add(okuyucu.GetString(1));
        return mevcut;
    }

    private void OrnekOdalariEkle()
    {
        if (_db.Odalar.Any()) return;

        _db.Odalar.AddRange(
            new StandartOda(101, 1500m, 1, "Wi-Fi, Klima, TV"),
            new StandartOda(102, 1650m, 1, "Wi-Fi, Klima, Balkon"),
            new DeluxeOda(103, 2400m, 1, "Balkon, Deniz Manzarası, Minibar"),
            new SuitOda(201, 4000m, 2, "Jakuzi, Panoramik Manzara, VIP Servis"),
            new AileOdasi(301, 3500m, 3, "2 Yatak Odası, Balkon, Oturma Alanı"));
        _db.SaveChanges();
    }
}
