namespace Otel.Core;

public class Misafir
{
    public int Id { get; private set; }
    public string AdSoyad { get; }
    public string Eposta { get; }

    public Misafir(string adSoyad, string eposta)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            throw new ArgumentException("Ad soyad boş olamaz.", nameof(adSoyad));
        if (string.IsNullOrWhiteSpace(eposta) || !eposta.Contains('@'))
            throw new ArgumentException("Geçerli bir e-posta girin.", nameof(eposta));
        AdSoyad = adSoyad.Trim();
        Eposta = eposta.Trim();
    }
}
