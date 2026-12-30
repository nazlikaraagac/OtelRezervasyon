namespace Otel.Core;

// Servis verinin nerede tutulduğunu bilmez; yalnızca bu arayüzü kullanır.
public interface IOtelDeposu
{
    IReadOnlyList<Oda> Odalar();
    IReadOnlyList<Rezervasyon> Rezervasyonlar();
    void Ekle(Rezervasyon rezervasyon);
    void Kaydet();
}

// Veritabanı olmadan deneme yapmak için.
public class BellekDeposu : IOtelDeposu
{
    private readonly List<Oda> _odalar;
    private readonly List<Rezervasyon> _rezervasyonlar = new();

    public BellekDeposu(IEnumerable<Oda> odalar) => _odalar = odalar.ToList();

    public IReadOnlyList<Oda> Odalar() => _odalar;
    public IReadOnlyList<Rezervasyon> Rezervasyonlar() => _rezervasyonlar;
    public void Ekle(Rezervasyon rezervasyon) => _rezervasyonlar.Add(rezervasyon);
    public void Kaydet() { }
}
