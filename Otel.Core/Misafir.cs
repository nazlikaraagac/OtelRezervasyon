namespace Otel.Core;

public class Misafir
{
    public int Id { get; private set; }
    public string AdSoyad { get; private set; }
    public string Eposta { get; private set; }
    public string Telefon { get; private set; }
    public string TcKimlik { get; private set; }
    public string Notlar { get; private set; }

    public Misafir(string adSoyad, string eposta)
        : this(adSoyad, eposta, "", "", "") { }

    public Misafir(string adSoyad, string eposta, string telefon, string tcKimlik = "", string notlar = "")
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            throw new ArgumentException("Ad soyad boş olamaz.", nameof(adSoyad));
        if (string.IsNullOrWhiteSpace(eposta) || !eposta.Contains('@'))
            throw new ArgumentException("Geçerli bir e-posta girin.", nameof(eposta));
        AdSoyad = adSoyad.Trim();
        Eposta = eposta.Trim();
        Telefon = telefon?.Trim() ?? "";
        TcKimlik = tcKimlik?.Trim() ?? "";
        Notlar = notlar?.Trim() ?? "";
    }

    public void Guncelle(string adSoyad, string eposta, string telefon, string tcKimlik, string notlar)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            throw new ArgumentException("Ad soyad boş olamaz.", nameof(adSoyad));
        if (string.IsNullOrWhiteSpace(eposta) || !eposta.Contains('@'))
            throw new ArgumentException("Geçerli bir e-posta girin.", nameof(eposta));
        AdSoyad = adSoyad.Trim();
        Eposta = eposta.Trim();
        Telefon = telefon?.Trim() ?? "";
        TcKimlik = tcKimlik?.Trim() ?? "";
        Notlar = notlar?.Trim() ?? "";
    }
}
