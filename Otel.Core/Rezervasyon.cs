namespace Otel.Core;

public enum RezervasyonDurumu
{
    Onayli = 0,
    GirisYapildi = 1,
    CikisYapildi = 2,
    IptalEdildi = 3
}

public class EkstraHarcama
{
    public int Id { get; private set; }
    public string Aciklama { get; private set; }
    public decimal Tutar { get; private set; }
    public DateTime Tarih { get; private set; }

    private EkstraHarcama()
    {
        Aciklama = "";
    }

    public EkstraHarcama(string aciklama, decimal tutar, DateTime? tarih = null)
    {
        if (string.IsNullOrWhiteSpace(aciklama))
            throw new ArgumentException("Harcama açıklaması boş olamaz.", nameof(aciklama));
        if (tutar <= 0)
            throw new ArgumentOutOfRangeException(nameof(tutar), "Harcama tutarı pozitif olmalı.");
        Aciklama = aciklama.Trim();
        Tutar = tutar;
        Tarih = tarih ?? DateTime.Now;
    }
}

public class Rezervasyon
{
    public int Id { get; private set; }
    public Oda Oda { get; }
    public Misafir Misafir { get; }
    public DateOnly Giris { get; }
    public DateOnly Cikis { get; }
    public bool IptalEdildi { get; private set; }
    public RezervasyonDurumu Durum { get; private set; } = RezervasyonDurumu.Onayli;
    public List<EkstraHarcama> Ekstralar { get; } = new();

    public int GeceSayisi => Cikis.DayNumber - Giris.DayNumber;
    public decimal KonaklamaTutari => Oda.UcretHesapla(GeceSayisi);
    public decimal EkstraToplam => Ekstralar.Sum(e => e.Tutar);
    public decimal Tutar => KonaklamaTutari + EkstraToplam;

    // Entity Framework kayıtları okurken bu kurucuyu kullanır.
    private Rezervasyon()
    {
        Oda = null!;
        Misafir = null!;
    }

    public Rezervasyon(Oda oda, Misafir misafir, DateOnly giris, DateOnly cikis)
    {
        if (cikis <= giris)
            throw new ArgumentException("Çıkış tarihi girişten sonra olmalı.");
        Oda = oda;
        Misafir = misafir;
        Giris = giris;
        Cikis = cikis;
        Durum = RezervasyonDurumu.Onayli;
    }

    // Çıkış günü başka bir misafir giriş yapabilir.
    public bool CakisiyorMu(DateOnly giris, DateOnly cikis) =>
        !IptalEdildi && Durum != RezervasyonDurumu.CikisYapildi && giris < Cikis && Giris < cikis;

    public void GirisYap()
    {
        if (IptalEdildi || Durum == RezervasyonDurumu.IptalEdildi)
            throw new InvalidOperationException("İptal edilen rezervasyona check-in yapılamaz.");
        if (Durum == RezervasyonDurumu.GirisYapildi)
            throw new InvalidOperationException("Bu rezervasyon için zaten check-in yapılmış.");
        if (Durum == RezervasyonDurumu.CikisYapildi)
            throw new InvalidOperationException("Çıkışı tamamlanmış rezervasyona check-in yapılamaz.");
        Durum = RezervasyonDurumu.GirisYapildi;
    }

    public void CikisYap()
    {
        if (Durum != RezervasyonDurumu.GirisYapildi)
            throw new InvalidOperationException("Check-out için önce misafirin check-in yapmış olması gerekir.");
        Durum = RezervasyonDurumu.CikisYapildi;
    }

    public EkstraHarcama EkstraEkle(string aciklama, decimal tutar)
    {
        if (IptalEdildi || Durum == RezervasyonDurumu.IptalEdildi)
            throw new InvalidOperationException("İptal edilen rezervasyona ekstra eklenemez.");
        if (Durum == RezervasyonDurumu.CikisYapildi)
            throw new InvalidOperationException("Çıkışı yapılmış rezervasyona ekstra eklenemez.");
        var ekstra = new EkstraHarcama(aciklama, tutar);
        Ekstralar.Add(ekstra);
        return ekstra;
    }

    public void EkstraSil(EkstraHarcama ekstra)
    {
        if (IptalEdildi || Durum == RezervasyonDurumu.IptalEdildi)
            throw new InvalidOperationException("İptal edilen rezervasyondan ekstra silinemez.");
        if (Durum == RezervasyonDurumu.CikisYapildi)
            throw new InvalidOperationException("Çıkışı yapılmış rezervasyondan ekstra silinemez.");
        if (!Ekstralar.Remove(ekstra))
            throw new InvalidOperationException("Ekstra harcama bu rezervasyonda bulunamadı.");
    }

    public void IptalEt()
    {
        if (Durum == RezervasyonDurumu.CikisYapildi)
            throw new InvalidOperationException("Çıkışı tamamlanmış rezervasyon iptal edilemez.");
        IptalEdildi = true;
        Durum = RezervasyonDurumu.IptalEdildi;
    }
}
