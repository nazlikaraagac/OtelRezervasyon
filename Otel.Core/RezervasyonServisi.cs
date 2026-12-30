namespace Otel.Core;

public class RezervasyonServisi
{
    private readonly IOtelDeposu _depo;

    public RezervasyonServisi(IOtelDeposu depo) => _depo = depo;

    public IReadOnlyList<Rezervasyon> Rezervasyonlar => _depo.Rezervasyonlar();

    public IReadOnlyList<Oda> MusaitOdalar(DateOnly giris, DateOnly cikis, int kisiSayisi)
    {
        if (cikis <= giris)
            throw new ArgumentException("Çıkış tarihi girişten sonra olmalı.");

        var rezervasyonlar = _depo.Rezervasyonlar();
        return _depo.Odalar()
            .Where(o => o.Kapasite >= kisiSayisi &&
                        !rezervasyonlar.Any(r => r.Oda == o && r.CakisiyorMu(giris, cikis)))
            .OrderBy(o => o.Numara)
            .ToList();
    }

    public Rezervasyon RezervasyonYap(Oda oda, Misafir misafir, DateOnly giris,
                                      DateOnly cikis, IOdemeYontemi odeme)
    {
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
}
