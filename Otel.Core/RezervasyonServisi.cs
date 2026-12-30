namespace Otel.Core;

public record OtelOzeti(
    int ToplamOda,
    int BugunDoluOda,
    int TemizlikteOda,
    int BakimdaOda,
    int MusaitOda,
    double DolulukOrani,
    int AktifRezervasyon,
    int IptalRezervasyon,
    decimal ToplamGelir,
    int BugunGirisSayisi,
    int BugunCikisSayisi);

public class RezervasyonServisi
{
    private readonly IOtelDeposu _depo;

    public RezervasyonServisi(IOtelDeposu depo) => _depo = depo;

    public IReadOnlyList<Oda> Odalar => _depo.Odalar().OrderBy(o => o.Numara).ToList();
    public IReadOnlyList<Misafir> Misafirler => _depo.Misafirler().OrderBy(m => m.AdSoyad).ToList();
    public IReadOnlyList<Rezervasyon> Rezervasyonlar => _depo.Rezervasyonlar();

    public IReadOnlyList<Oda> MusaitOdalar(DateOnly giris, DateOnly cikis, int kisiSayisi, bool tamKapasite = false)
    {
        if (cikis <= giris)
            throw new ArgumentException("Çıkış tarihi girişten sonra olmalı.");

        var rezervasyonlar = _depo.Rezervasyonlar();
        var uygunlar = _depo.Odalar()
            .Where(o => o.Durum == OdaDurumu.Musait &&
                        o.Kapasite >= kisiSayisi &&
                        !rezervasyonlar.Any(r => r.Oda == o && r.CakisiyorMu(giris, cikis)))
            .OrderBy(o => o.Numara)
            .ToList();

        if (!tamKapasite || uygunlar.Count == 0)
            return uygunlar;

        // Tam eşleşen kapasite varsa yalnızca onları döndür; yoksa (örn. 1 kişi) en yakın en küçük kapasiteyi döndür.
        var tamEslesen = uygunlar.Where(o => o.Kapasite == kisiSayisi).ToList();
        if (tamEslesen.Count > 0)
            return tamEslesen;

        var enYakinKapasite = uygunlar.Min(o => o.Kapasite);
        return uygunlar.Where(o => o.Kapasite == enYakinKapasite).ToList();
    }

    public Rezervasyon RezervasyonYap(Oda oda, Misafir misafir, DateOnly giris,
                                      DateOnly cikis, IOdemeYontemi odeme)
    {
        if (oda.Durum != OdaDurumu.Musait)
            throw new InvalidOperationException("Oda şu anda rezervasyona kapalı (temizlikte veya bakımda).");

        var rezervasyon = new Rezervasyon(oda, misafir, giris, cikis);

        if (_depo.Rezervasyonlar().Any(r => r.Oda == oda && r.CakisiyorMu(giris, cikis)))
            throw new InvalidOperationException("Oda bu tarihlerde dolu.");
        if (!odeme.Ode(rezervasyon.Tutar))
            throw new InvalidOperationException("Ödeme reddedildi.");

        _depo.Ekle(rezervasyon);
        _depo.Kaydet();
        return rezervasyon;
    }

    public void IptalEt(Rezervasyon rezervasyon)
    {
        rezervasyon.IptalEt();
        _depo.Kaydet();
    }

    public void CheckInYap(Rezervasyon rezervasyon)
    {
        rezervasyon.GirisYap();
        _depo.Kaydet();
    }

    public void CheckOutYap(Rezervasyon rezervasyon)
    {
        rezervasyon.CikisYap();
        // Misafir çıkış yaptığında oda otomatik temizlik durumuna alınır.
        rezervasyon.Oda.DurumDegistir(OdaDurumu.Temizlikte);
        _depo.Kaydet();
    }

    public EkstraHarcama EkstraHarcamaEkle(Rezervasyon rezervasyon, string aciklama, decimal tutar)
    {
        var ekstra = rezervasyon.EkstraEkle(aciklama, tutar);
        _depo.Kaydet();
        return ekstra;
    }

    public void EkstraHarcamaSil(Rezervasyon rezervasyon, EkstraHarcama ekstra)
    {
        rezervasyon.EkstraSil(ekstra);
        _depo.Kaydet();
    }

    public Misafir MisafirEkle(string adSoyad, string eposta, string telefon, string tcKimlik = "", string notlar = "")
    {
        var misafir = new Misafir(adSoyad, eposta, telefon, tcKimlik, notlar);
        _depo.MisafirEkle(misafir);
        _depo.Kaydet();
        return misafir;
    }

    public void MisafirGuncelle(Misafir misafir, string adSoyad, string eposta, string telefon, string tcKimlik, string notlar)
    {
        misafir.Guncelle(adSoyad, eposta, telefon, tcKimlik, notlar);
        _depo.Kaydet();
    }

    public void MisafirSil(Misafir misafir)
    {
        var aktifRezVar = _depo.Rezervasyonlar().Any(r =>
            (ReferenceEquals(r.Misafir, misafir) || (misafir.Id > 0 && r.Misafir.Id == misafir.Id)) &&
            !r.IptalEdildi &&
            r.Durum is RezervasyonDurumu.Onayli or RezervasyonDurumu.GirisYapildi);

        if (aktifRezVar)
            throw new InvalidOperationException("Aktif rezervasyonu bulunan misafir silinemez. Önce rezervasyonu iptal edin veya check-out yapın.");

        _depo.MisafirSil(misafir);
        _depo.Kaydet();
    }

    public IReadOnlyList<Rezervasyon> MisafirGecmisi(Misafir misafir) =>
        _depo.Rezervasyonlar()
            .Where(r => r.Misafir.Id == misafir.Id || ReferenceEquals(r.Misafir, misafir))
            .OrderByDescending(r => r.Giris)
            .ToList();

    public Oda OdaEkle(int numara, string tip, decimal gecelikFiyat, int kat, string ozellikler)
    {
        if (_depo.Odalar().Any(o => o.Numara == numara))
            throw new InvalidOperationException($"Oda {numara} zaten kayıtlı.");

        Oda oda = tip switch
        {
            "Standart" => new StandartOda(numara, gecelikFiyat, kat, ozellikler),
            "Deluxe" => new DeluxeOda(numara, gecelikFiyat, kat, ozellikler),
            "Aile" => new AileOdasi(numara, gecelikFiyat, kat, ozellikler),
            "Suit" => new SuitOda(numara, gecelikFiyat, kat, ozellikler),
            _ => throw new ArgumentException($"Geçersiz oda tipi: {tip}")
        };

        _depo.OdaEkle(oda);
        _depo.Kaydet();
        return oda;
    }

    public void OdaGuncelle(Oda oda, decimal gecelikFiyat, int kat, string ozellikler)
    {
        oda.Guncelle(gecelikFiyat, kat, ozellikler);
        _depo.Kaydet();
    }

    public void OdaDurumuDegistir(Oda oda, OdaDurumu durum)
    {
        oda.DurumDegistir(durum);
        _depo.Kaydet();
    }

    public void OdaSil(Oda oda)
    {
        var aktifRezVar = _depo.Rezervasyonlar().Any(r =>
            r.Oda.Numara == oda.Numara &&
            !r.IptalEdildi &&
            r.Durum is RezervasyonDurumu.Onayli or RezervasyonDurumu.GirisYapildi);

        if (aktifRezVar)
            throw new InvalidOperationException("Aktif rezervasyonu bulunan oda silinemez.");

        _depo.OdaSil(oda);
        _depo.Kaydet();
    }

    public OtelOzeti OzetGetir(DateOnly bugun)
    {
        var odalar = _depo.Odalar();
        var rezervasyonlar = _depo.Rezervasyonlar();
        var aktifler = rezervasyonlar.Where(r => !r.IptalEdildi && r.Durum != RezervasyonDurumu.IptalEdildi).ToList();

        var bugunDolu = odalar.Count(o => aktifler.Any(r =>
            r.Oda == o &&
            r.Durum != RezervasyonDurumu.CikisYapildi &&
            (r.Durum == RezervasyonDurumu.GirisYapildi || (r.Giris <= bugun && bugun < r.Cikis))));
        var temizlikte = odalar.Count(o => o.Durum == OdaDurumu.Temizlikte);
        var bakimda = odalar.Count(o => o.Durum == OdaDurumu.Bakimda);
        var musait = odalar.Count(o => o.Durum == OdaDurumu.Musait &&
                                       !aktifler.Any(r => r.Oda == o && r.Durum != RezervasyonDurumu.CikisYapildi &&
                                                          (r.Durum == RezervasyonDurumu.GirisYapildi || (r.Giris <= bugun && bugun < r.Cikis))));
        var doluluk = odalar.Count == 0 ? 0 : Math.Round(bugunDolu * 100.0 / odalar.Count, 1);

        return new OtelOzeti(
            ToplamOda: odalar.Count,
            BugunDoluOda: bugunDolu,
            TemizlikteOda: temizlikte,
            BakimdaOda: bakimda,
            MusaitOda: musait,
            DolulukOrani: doluluk,
            AktifRezervasyon: aktifler.Count(r => r.Durum != RezervasyonDurumu.CikisYapildi),
            IptalRezervasyon: rezervasyonlar.Count - aktifler.Count,
            ToplamGelir: aktifler.Sum(r => r.Tutar),
            BugunGirisSayisi: aktifler.Count(r => r.Giris == bugun && r.Durum == RezervasyonDurumu.Onayli),
            BugunCikisSayisi: aktifler.Count(r => r.Cikis == bugun && r.Durum == RezervasyonDurumu.GirisYapildi));
    }
}
