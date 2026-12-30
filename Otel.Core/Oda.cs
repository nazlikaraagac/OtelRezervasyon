namespace Otel.Core;

// Soyut sınıf: tek başına "oda" nesnesi oluşturulamaz.
public abstract class Oda
{
    public int Numara { get; }
    public decimal GecelikFiyat { get; }
    public abstract int Kapasite { get; }

    protected Oda(int numara, decimal gecelikFiyat)
    {
        if (gecelikFiyat <= 0)
            throw new ArgumentOutOfRangeException(nameof(gecelikFiyat), "Fiyat pozitif olmalı.");
        Numara = numara;
        GecelikFiyat = gecelikFiyat;
    }

    // Alt sınıflar fiyat hesabını değiştirebilir (çok biçimlilik).
    public virtual decimal UcretHesapla(int geceSayisi) => GecelikFiyat * geceSayisi;
}

public class StandartOda : Oda
{
    public StandartOda(int numara, decimal gecelikFiyat) : base(numara, gecelikFiyat) { }
    public override int Kapasite => 2;
}

public class SuitOda : Oda
{
    public SuitOda(int numara, decimal gecelikFiyat) : base(numara, gecelikFiyat) { }
    public override int Kapasite => 4;

    // Suitte 5 gece ve üzeri konaklamaya %10 indirim.
    public override decimal UcretHesapla(int geceSayisi)
    {
        var tutar = base.UcretHesapla(geceSayisi);
        return geceSayisi >= 5 ? tutar * 0.90m : tutar;
    }
}
