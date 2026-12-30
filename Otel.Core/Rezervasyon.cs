namespace Otel.Core;

public class Rezervasyon
{
    public int Id { get; private set; }
    public Oda Oda { get; }
    public Misafir Misafir { get; }
    public DateOnly Giris { get; }
    public DateOnly Cikis { get; }
    public bool IptalEdildi { get; private set; }

    public int GeceSayisi => Cikis.DayNumber - Giris.DayNumber;
    public decimal Tutar => Oda.UcretHesapla(GeceSayisi);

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
    }

    // Çıkış günü başka bir misafir giriş yapabilir.
    public bool CakisiyorMu(DateOnly giris, DateOnly cikis) =>
        !IptalEdildi && giris < Cikis && Giris < cikis;

    public void IptalEt() => IptalEdildi = true;
}
