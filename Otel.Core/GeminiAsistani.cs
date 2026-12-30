using System.Net.Http.Json;
using System.Text.Json;

namespace Otel.Core;

// Kullanıcının cümlesinden çıkarılan arama ölçütleri.
public record AramaOlcutu(
    DateOnly Giris,
    DateOnly Cikis,
    int KisiSayisi,
    decimal? EnFazlaGecelik,
    string? OdaTipi = null,
    bool TamKapasite = false);

// Cümleyi Gemini API ile arama ölçütlerine çevirir. Rezervasyon yapmaz.
// API'ye yalnızca yazılan cümle ve bugünün tarihi gider.
public class GeminiAsistani
{
    // Hızlı model önce denenir; sunucu yoğun (503) veya zaman aşımı olursa yedek modellere geçilir.
    private static readonly string[] Modeller = { "gemini-3.5-flash-lite", "gemini-3.5-flash", "gemini-flash-lite-latest" };
    private readonly TimeSpan _bekleme;
    private readonly HttpClient _http;
    private readonly string _apiAnahtari;

    public GeminiAsistani(HttpClient http, string apiAnahtari, TimeSpan? bekleme = null)
    {
        _bekleme = bekleme ?? TimeSpan.FromSeconds(2);
        _http = http;
        _apiAnahtari = apiAnahtari;
    }

    public async Task<AramaOlcutu> CozumleAsync(string cumle, DateOnly bugun)
    {
        if (string.IsNullOrWhiteSpace(cumle))
            throw new ArgumentException("Önce ne aradığınızı yazın.");

        var govde = new
        {
            systemInstruction = new
            {
                parts = new[] { new { text =
                    $"Bir otel arama asistanısın. Bugün {bugun:yyyy-MM-dd} ({bugun.DayOfWeek}). " +
                    "Oteldeki oda tipleri ve kapasiteleri: Standart (2 kişi), Deluxe (3 kişi), Suit (4 kişi), Aile (5 kişi). " +
                    "Cümleden giriş tarihi, çıkış tarihi (yyyy-MM-dd), kişi sayısı, varsa gecelik en yüksek fiyat (TL), " +
                    "varsa oda tipi (Standart, Deluxe, Suit veya Aile) ve tamKapasite bilgisini çıkar. " +
                    "Kullanıcı '2 kişilik', '3 kişilik', '2 kişi' gibi belirli bir kişi sayısı yazdıysa ve 'en az / ve üzeri' demediyse tamKapasite=true yap. " +
                    "Gece sayısı yoksa 1 gece, kişi sayısı yoksa 2 kişi (tamKapasite=false), tarih yoksa giriş yarın kabul et." } }
            },
            contents = new[] { new { role = "user", parts = new[] { new { text = cumle } } } },
            generationConfig = new
            {
                responseMimeType = "application/json",
                responseSchema = new
                {
                    type = "OBJECT",
                    properties = new
                    {
                        giris = new { type = "STRING" },
                        cikis = new { type = "STRING" },
                        kisi = new { type = "INTEGER" },
                        enFazlaGecelik = new { type = "NUMBER", nullable = true },
                        odaTipi = new { type = "STRING", nullable = true },
                        tamKapasite = new { type = "BOOLEAN", nullable = true }
                    },
                    required = new[] { "giris", "cikis", "kisi" }
                }
            }
        };

        return Ayristir(await GonderAsync(govde), bugun);
    }

    private async Task<string> GonderAsync(object govde)
    {
        var kod = 0;
        for (var deneme = 0; deneme < Modeller.Length; deneme++)
        {
            if (deneme > 0) await Task.Delay(_bekleme);

            using var istek = new HttpRequestMessage(HttpMethod.Post,
                $"https://generativelanguage.googleapis.com/v1beta/models/{Modeller[deneme]}:generateContent");
            istek.Headers.Add("x-goog-api-key", _apiAnahtari);
            istek.Content = JsonContent.Create(govde);

            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
                using var cevap = await _http.SendAsync(istek, cts.Token);
                if (cevap.IsSuccessStatusCode)
                    return await cevap.Content.ReadAsStringAsync(cts.Token);
                kod = (int)cevap.StatusCode;
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                if (deneme == Modeller.Length - 1)
                    throw new InvalidOperationException("Asistana ulaşılamadı. İnternet bağlantısını kontrol edin.");
                continue;
            }

            if (kod is not (500 or 503)) break;
        }

        throw new InvalidOperationException(kod switch
        {
            429 => "Ücretsiz kullanım sınırı doldu. Biraz sonra tekrar deneyin.",
            500 or 503 => $"Google sunucuları şu an yoğun (hata {kod}). Biraz sonra tekrar deneyin.",
            400 or 401 or 403 => $"API anahtarı kabul edilmedi (hata {kod}).",
            _ => $"Asistan isteği başarısız oldu (hata {kod})."
        });
    }

    private static AramaOlcutu Ayristir(string yanit, DateOnly bugun)
    {
        AramaOlcutu olcut;
        try
        {
            using var belge = JsonDocument.Parse(yanit);
            var metin = string.Concat(belge.RootElement.GetProperty("candidates")[0]
                .GetProperty("content").GetProperty("parts").EnumerateArray()
                .Where(p => p.TryGetProperty("text", out _) && !p.TryGetProperty("thought", out _))
                .Select(p => p.GetProperty("text").GetString()));

            using var sonuc = JsonDocument.Parse(metin);
            var k = sonuc.RootElement;
            decimal? fiyat = k.TryGetProperty("enFazlaGecelik", out var f) &&
                             f.ValueKind == JsonValueKind.Number && f.GetDecimal() > 0
                ? f.GetDecimal() : null;

            string? odaTipi = null;
            if (k.TryGetProperty("odaTipi", out var t) && t.ValueKind == JsonValueKind.String)
            {
                var deger = t.GetString()?.Trim();
                odaTipi = deger?.ToLowerInvariant() switch
                {
                    "standart" => "Standart",
                    "deluxe" => "Deluxe",
                    "suit" or "süit" => "Suit",
                    "aile" => "Aile",
                    _ => null
                };
            }

            var tamKapasite = k.TryGetProperty("tamKapasite", out var tk) && tk.ValueKind == JsonValueKind.True;

            olcut = new AramaOlcutu(
                DateOnly.ParseExact(k.GetProperty("giris").GetString()!, "yyyy-MM-dd"),
                DateOnly.ParseExact(k.GetProperty("cikis").GetString()!, "yyyy-MM-dd"),
                k.GetProperty("kisi").GetInt32(),
                fiyat,
                odaTipi,
                tamKapasite);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or FormatException
                                      or InvalidOperationException or IndexOutOfRangeException or ArgumentNullException)
        {
            throw new InvalidOperationException("Asistanın cevabı anlaşılamadı. Cümleyi değiştirip deneyin.");
        }

        if (olcut.Giris < bugun || olcut.Cikis <= olcut.Giris)
            throw new InvalidOperationException("Anlaşılan tarihler geçersiz. Tarihleri açıkça yazın.");
        if (olcut.KisiSayisi < 1 || olcut.KisiSayisi > 5)
            throw new InvalidOperationException("Odalarımız 1 ile 5 kişi arası içindir.");
        return olcut;
    }
}
