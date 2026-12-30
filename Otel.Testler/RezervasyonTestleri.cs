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
    public void DeluxeVeAileOda_UzunKonaklamadaIndirimUygular()
    {
        Assert.Equal(7600m, new DeluxeOda(103, 2000m).UcretHesapla(4));
        Assert.Equal(13800m, new AileOdasi(301, 3000m).UcretHesapla(5));
    }

    [Fact]
    public void TemizlikteVeyaBakimdaOda_MusaitGosterilmezVeRezerveEdilemez()
    {
        var servis = Servis();
        var oda = servis.Odalar[0];
        servis.OdaDurumuDegistir(oda, OdaDurumu.Temizlikte);

        Assert.DoesNotContain(oda, servis.MusaitOdalar(Giris, Cikis, 1));
        Assert.Throws<InvalidOperationException>(() =>
            servis.RezervasyonYap(oda, YeniMisafir(), Giris, Cikis, new NakitOdeme()));
    }

    [Fact]
    public void OdaEkleVeGuncelle_CalisirVeAyniNumarayiReddeder()
    {
        var servis = Servis();
        var yeni = servis.OdaEkle(305, "Deluxe", 2500m, 3, "Balkon, Manzara");
        Assert.IsType<DeluxeOda>(yeni);
        Assert.Equal(3, yeni.Kapasite);

        servis.OdaGuncelle(yeni, 2750m, 3, "Balkon, Deniz Manzarası");
        Assert.Equal(2750m, yeni.GecelikFiyat);

        Assert.Throws<InvalidOperationException>(() =>
            servis.OdaEkle(305, "Standart", 1500m, 3, ""));
    }

    [Fact]
    public void OzetGetir_DolulukVeGeliriDogruHesaplar()
    {
        var servis = Servis();
        var oda = servis.Odalar[0];
        servis.RezervasyonYap(oda, YeniMisafir(), Giris, Cikis, new NakitOdeme());
        servis.OdaDurumuDegistir(servis.Odalar[1], OdaDurumu.Bakimda);

        var ozet = servis.OzetGetir(Giris);
        Assert.Equal(2, ozet.ToplamOda);
        Assert.Equal(1, ozet.BugunDoluOda);
        Assert.Equal(1, ozet.BakimdaOda);
        Assert.Equal(50.0, ozet.DolulukOrani);
        Assert.Equal(5000m, ozet.ToplamGelir);
        Assert.Equal(1, ozet.BugunGirisSayisi);
    }

    [Fact]
    public void TamKapasiteFiltresi_IkiKisilikteDortKisilikOdayiGostermez()
    {
        var servis = Servis();
        var odalar = servis.MusaitOdalar(Giris, Cikis, 2, tamKapasite: true);

        var oda = Assert.Single(odalar);
        Assert.Equal(2, oda.Kapasite);
        Assert.IsType<StandartOda>(oda);
    }

    [Fact]
    public void CheckInOutVeEkstraHarcama_OdayiTemizligeAlirVeTutariGunceller()
    {
        var servis = Servis();
        var oda = servis.Odalar[0];
        var rez = servis.RezervasyonYap(oda, YeniMisafir(), Giris, Cikis, new NakitOdeme());

        servis.CheckInYap(rez);
        Assert.Equal(RezervasyonDurumu.GirisYapildi, rez.Durum);

        servis.EkstraHarcamaEkle(rez, "Kahvaltı", 350m);
        servis.EkstraHarcamaEkle(rez, "Spa", 900m);
        Assert.Equal(1250m, rez.EkstraToplam);
        Assert.Equal(6250m, rez.Tutar);

        servis.CheckOutYap(rez);
        Assert.Equal(RezervasyonDurumu.CikisYapildi, rez.Durum);
        Assert.Equal(OdaDurumu.Temizlikte, oda.Durum);
    }

    [Fact]
    public void MisafirYonetimi_EkleGuncelleVeGecmisCalisir()
    {
        var servis = Servis();
        var misafir = servis.MisafirEkle("Ali Yılmaz", "ali@example.com", "05551112233", "12345678901", "VIP");
        servis.RezervasyonYap(servis.Odalar[0], misafir, Giris, Cikis, new NakitOdeme());

        servis.MisafirGuncelle(misafir, "Ali Yılmaz", "ali@example.com", "05559998877", "12345678901", "Deniz manzarası sever");
        Assert.Equal("05559998877", misafir.Telefon);
        Assert.Single(servis.MisafirGecmisi(misafir));
    }

    [Fact]
    public void MisafirVeOdaSilme_AktifRezervasyonVarkenEngellenirSonraCalisir()
    {
        var servis = Servis();
        var misafir = servis.MisafirEkle("Ayşe Demir", "ayse@example.com", "05550001122");
        var oda = servis.Odalar[0];
        var rez = servis.RezervasyonYap(oda, misafir, Giris, Cikis, new NakitOdeme());

        Assert.Throws<InvalidOperationException>(() => servis.MisafirSil(misafir));
        Assert.Throws<InvalidOperationException>(() => servis.OdaSil(oda));

        var ekstra = servis.EkstraHarcamaEkle(rez, "Minibar", 250m);
        servis.EkstraHarcamaSil(rez, ekstra);
        Assert.Equal(0m, rez.EkstraToplam);

        servis.IptalEt(rez);
        servis.MisafirSil(misafir);
        Assert.DoesNotContain(misafir, servis.Misafirler);

        servis.OdaSil(oda);
        Assert.DoesNotContain(oda, servis.Odalar);
    }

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
