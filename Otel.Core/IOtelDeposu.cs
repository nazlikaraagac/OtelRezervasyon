namespace Otel.Core;

// Servis verinin nerede tutulduğunu bilmez; yalnızca bu arayüzü kullanır.
public interface IOtelDeposu
{
    IReadOnlyList<Oda> Odalar();
    IReadOnlyList<Misafir> Misafirler();
    IReadOnlyList<Rezervasyon> Rezervasyonlar();
    void OdaEkle(Oda oda);
    void OdaSil(Oda oda);
    void MisafirEkle(Misafir misafir);
    void MisafirSil(Misafir misafir);
    void Ekle(Rezervasyon rezervasyon);
    void Kaydet();
}

// Veritabanı olmadan deneme yapmak için.
public class BellekDeposu : IOtelDeposu
{
    private readonly List<Oda> _odalar;
    private readonly List<Misafir> _misafirler = new();
    private readonly List<Rezervasyon> _rezervasyonlar = new();

    public BellekDeposu(IEnumerable<Oda> odalar) => _odalar = odalar.ToList();

    public IReadOnlyList<Oda> Odalar() => _odalar;
    public IReadOnlyList<Misafir> Misafirler() => _misafirler;
    public IReadOnlyList<Rezervasyon> Rezervasyonlar() => _rezervasyonlar;
    public void OdaEkle(Oda oda) => _odalar.Add(oda);
    public void OdaSil(Oda oda)
    {
        _rezervasyonlar.RemoveAll(r => r.Oda == oda);
        _odalar.Remove(oda);
    }
    public void MisafirEkle(Misafir misafir) => _misafirler.Add(misafir);
    public void MisafirSil(Misafir misafir)
    {
        _rezervasyonlar.RemoveAll(r => ReferenceEquals(r.Misafir, misafir) || (misafir.Id > 0 && r.Misafir.Id == misafir.Id));
        _misafirler.Remove(misafir);
    }
    public void Ekle(Rezervasyon rezervasyon)
    {
        if (!_misafirler.Contains(rezervasyon.Misafir))
            _misafirler.Add(rezervasyon.Misafir);
        _rezervasyonlar.Add(rezervasyon);
    }
    public void Kaydet() { }
}
