using Microsoft.Data.Sqlite;
using Otel.Core;
using Otel.Data;
using Xunit;

namespace Otel.Testler;

public class RezervasyonTestleri
{
    private static readonly DateOnly Giris = new(2027, 1, 10);
    private static readonly DateOnly Cikis = new(2027, 1, 15);
    private static Misafir YeniMisafir() => new("Test Misafir", "test@example.com");

    private static RezervasyonServisi Servis() => new(new BellekDeposu(new Oda[]
    {
        new StandartOda(101, 1000m),
        new SuitOda(201, 2000m)
    }));

    [Fact]
    public void SuitOda_BesGece_IndirimUygular() =>
        Assert.Equal(9000m, new SuitOda(201, 2000m).UcretHesapla(5));

    [Fact]
    public void SuitOda_DortGece_IndirimUygulamaz() =>
        Assert.Equal(8000m, new SuitOda(201, 2000m).UcretHesapla(4));

    [Fact]
    public void CakisanRezervasyon_Reddedilir()
    {
        var servis = Servis();
        var oda = servis.MusaitOdalar(Giris, Cikis, 1)[0];
        servis.RezervasyonYap(oda, YeniMisafir(), Giris, Cikis, new NakitOdeme());

        Assert.Throws<InvalidOperationException>(() => servis.RezervasyonYap(
            oda, YeniMisafir(), Giris.AddDays(1), Cikis.AddDays(1), new NakitOdeme()));
    }

    [Fact]
    public void CikisGunu_YeniGirisYapilabilir()
    {
        var servis = Servis();
        var oda = servis.MusaitOdalar(Giris, Cikis, 1)[0];
        servis.RezervasyonYap(oda, YeniMisafir(), Giris, Cikis, new NakitOdeme());
        servis.RezervasyonYap(oda, YeniMisafir(), Cikis, Cikis.AddDays(2), new NakitOdeme());

        Assert.Equal(2, servis.Rezervasyonlar.Count);
    }

    [Fact]
    public void IptalEdilenOda_TekrarMusaitOlur()
    {
        var servis = Servis();
        var oda = servis.MusaitOdalar(Giris, Cikis, 3)[0];
        var rez = servis.RezervasyonYap(oda, YeniMisafir(), Giris, Cikis, new NakitOdeme());
        servis.IptalEt(rez);

        Assert.Contains(oda, servis.MusaitOdalar(Giris, Cikis, 3));
    }

    [Fact]
    public void ReddedilenOdeme_KayitOlusturmaz()
    {
        var servis = Servis();
        var oda = servis.MusaitOdalar(Giris, Cikis, 1)[0];

        Assert.Throws<InvalidOperationException>(() => servis.RezervasyonYap(
            oda, YeniMisafir(), Giris, Cikis, new SahteKartOdeme(10m)));
        Assert.Empty(servis.Rezervasyonlar);
    }

    [Fact]
    public void GecersizEposta_Reddedilir() =>
        Assert.Throws<ArgumentException>(() => new Misafir("Test", "gecersiz"));

    [Fact]
    public void Veritabani_RezervasyonuSaklarVeGeriOkur()
    {
        var dosya = Path.Combine(Path.GetTempPath(), $"otel-test-{Guid.NewGuid():N}.db");
        try
        {
            using (var depo = new SqliteDeposu(dosya))
            {
                var servis = new RezervasyonServisi(depo);
                var oda = servis.MusaitOdalar(Giris, Cikis, 4)[0];
                servis.RezervasyonYap(oda, YeniMisafir(), Giris, Cikis, new NakitOdeme());
            }

            using (var depo = new SqliteDeposu(dosya))
            {
                var rez = Assert.Single(depo.Rezervasyonlar());
                Assert.IsType<SuitOda>(rez.Oda);
                Assert.Equal("Test Misafir", rez.Misafir.AdSoyad);
                Assert.Equal(Giris, rez.Giris);
                Assert.Equal(5, depo.Odalar().Count);
            }
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            File.Delete(dosya);
        }
    }
}
