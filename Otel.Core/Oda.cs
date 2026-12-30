namespace Otel.Core;

public enum OdaDurumu
{
    Musait = 0,
    Temizlikte = 1,
    Bakimda = 2
}

// Soyut sınıf: tek başına "oda" nesnesi oluşturulamaz.
public abstract class Oda
{
    public int Numara { get; }
    public decimal GecelikFiyat { get; private set; }
    public int Kat { get; private set; }
    public string Ozellikler { get; private set; }
    public OdaDurumu Durum { get; private set; } = OdaDurumu.Musait;
    public abstract int Kapasite { get; }
    public abstract string TipAdi { get; }

    protected Oda(int numara, decimal gecelikFiyat, int kat, string ozellikler)
    {
        if (numara <= 0)
            throw new ArgumentOutOfRangeException(nameof(numara), "Oda numarası pozitif olmalı.");
        if (gecelikFiyat <= 0)
            throw new ArgumentOutOfRangeException(nameof(gecelikFiyat), "Fiyat pozitif olmalı.");
        if (kat < 0)
            throw new ArgumentOutOfRangeException(nameof(kat), "Kat bilgisi negatif olamaz.");
        Numara = numara;
        GecelikFiyat = gecelikFiyat;
        Kat = kat;
        Ozellikler = ozellikler?.Trim() ?? "";
    }

    public void Guncelle(decimal gecelikFiyat, int kat, string ozellikler)
    {
        if (gecelikFiyat <= 0)
            throw new ArgumentOutOfRangeException(nameof(gecelikFiyat), "Fiyat pozitif olmalı.");
        if (kat < 0)
            throw new ArgumentOutOfRangeException(nameof(kat), "Kat bilgisi negatif olamaz.");
        GecelikFiyat = gecelikFiyat;
        Kat = kat;
        Ozellikler = ozellikler?.Trim() ?? "";
    }

    public void DurumDegistir(OdaDurumu durum) => Durum = durum;

    // Alt sınıflar fiyat hesabını değiştirebilir (çok biçimlilik).
    public virtual decimal UcretHesapla(int geceSayisi) => GecelikFiyat * geceSayisi;
}

public class StandartOda : Oda
{
    public StandartOda(int numara, decimal gecelikFiyat)
        : this(numara, gecelikFiyat, Math.Max(1, numara / 100), "Wi-Fi, Klima, TV") { }

    public StandartOda(int numara, decimal gecelikFiyat, int kat, string ozellikler)
        : base(numara, gecelikFiyat, kat, ozellikler) { }

    public override int Kapasite => 2;
    public override string TipAdi => "Standart";
}

public class DeluxeOda : Oda
{
    public DeluxeOda(int numara, decimal gecelikFiyat)
        : this(numara, gecelikFiyat, Math.Max(1, numara / 100), "Balkon, Deniz Manzarası, Minibar") { }

    public DeluxeOda(int numara, decimal gecelikFiyat, int kat, string ozellikler)
        : base(numara, gecelikFiyat, kat, ozellikler) { }

    public override int Kapasite => 3;
    public override string TipAdi => "Deluxe";

    // Deluxe odada 4 gece ve üzeri konaklamaya %5 indirim.
    public override decimal UcretHesapla(int geceSayisi)
    {
        var tutar = base.UcretHesapla(geceSayisi);
        return geceSayisi >= 4 ? tutar * 0.95m : tutar;
    }
}

public class AileOdasi : Oda
{
    public AileOdasi(int numara, decimal gecelikFiyat)
        : this(numara, gecelikFiyat, Math.Max(1, numara / 100), "2 Yatak Odası, Balkon, Oturma Alanı") { }

    public AileOdasi(int numara, decimal gecelikFiyat, int kat, string ozellikler)
        : base(numara, gecelikFiyat, kat, ozellikler) { }

    public override int Kapasite => 5;
    public override string TipAdi => "Aile";

    // Aile odasında 5 gece ve üzeri konaklamaya %8 indirim.
    public override decimal UcretHesapla(int geceSayisi)
    {
        var tutar = base.UcretHesapla(geceSayisi);
        return geceSayisi >= 5 ? tutar * 0.92m : tutar;
    }
}

public class SuitOda : Oda
{
    public SuitOda(int numara, decimal gecelikFiyat)
        : this(numara, gecelikFiyat, Math.Max(1, numara / 100), "Jakuzi, Panoramik Manzara, VIP Servis") { }

    public SuitOda(int numara, decimal gecelikFiyat, int kat, string ozellikler)
        : base(numara, gecelikFiyat, kat, ozellikler) { }

    public override int Kapasite => 4;
    public override string TipAdi => "Suit";

    // Suitte 5 gece ve üzeri konaklamaya %10 indirim.
    public override decimal UcretHesapla(int geceSayisi)
    {
        var tutar = base.UcretHesapla(geceSayisi);
        return geceSayisi >= 5 ? tutar * 0.90m : tutar;
    }
}
