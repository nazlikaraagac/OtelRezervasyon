using System.Net;
using System.Text.Json;
using Otel.Core;
using Xunit;

namespace Otel.Testler;

// Gerçek API çağrılmaz; hazır bir cevap döndürülür.
public class AsistanTestleri
{
    private class SahteSunucu(HttpStatusCode kod, string govde) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal) =>
            Task.FromResult(new HttpResponseMessage(kod) { Content = new StringContent(govde) });
    }

    private static GeminiAsistani Asistan(string metin, HttpStatusCode kod = HttpStatusCode.OK)
    {
        var govde = JsonSerializer.Serialize(new
        {
            candidates = new[] { new { content = new { parts = new[] { new { text = metin } } } } }
        });
        return new GeminiAsistani(new HttpClient(new SahteSunucu(kod, govde)), "test");
    }

    private static readonly DateOnly Bugun = new(2026, 12, 30);

    [Fact]
    public async Task CumledenOlcutCikarilir()
    {
        var olcut = await Asistan("""{"giris":"2026-12-31","cikis":"2027-01-03","kisi":2,"enFazlaGecelik":2000}""")
            .CozumleAsync("yarın 3 gece", Bugun);

        Assert.Equal(new AramaOlcutu(new(2026, 12, 31), new(2027, 1, 3), 2, 2000m), olcut);
    }

    [Fact]
    public async Task CumledenOdaTipiVeTamKapasiteCikarilir()
    {
        var olcut = await Asistan("""{"giris":"2026-12-31","cikis":"2027-01-02","kisi":2,"enFazlaGecelik":null,"odaTipi":"Standart","tamKapasite":true}""")
            .CozumleAsync("2 kişilik standart oda", Bugun);

        Assert.Equal("Standart", olcut.OdaTipi);
        Assert.True(olcut.TamKapasite);
    }

    [Theory]
    [InlineData("""{"giris":"2026-01-01","cikis":"2026-01-02","kisi":2}""")]
    [InlineData("""{"giris":"2026-12-31","cikis":"2027-01-01","kisi":9}""")]
    [InlineData("anlamadım")]
    public async Task GecersizCevapReddedilir(string metin) =>
        await Assert.ThrowsAsync<InvalidOperationException>(() => Asistan(metin).CozumleAsync("oda", Bugun));

    private class SirayaGoreSunucu(params HttpStatusCode[] kodlar) : HttpMessageHandler
    {
        public int IstekSayisi { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken iptal)
        {
            var kod = kodlar[IstekSayisi++];
            const string govde = """{"candidates":[{"content":{"parts":[{"text":"{\"giris\":\"2026-12-31\",\"cikis\":\"2027-01-01\",\"kisi\":2}"}]}}]}""";
            return Task.FromResult(new HttpResponseMessage(kod) { Content = new StringContent(govde) });
        }
    }

    [Fact]
    public async Task SunucuYogunsaTekrarDenenir()
    {
        var sunucu = new SirayaGoreSunucu(HttpStatusCode.ServiceUnavailable, HttpStatusCode.OK);
        var asistan = new GeminiAsistani(new HttpClient(sunucu), "test", TimeSpan.Zero);

        var olcut = await asistan.CozumleAsync("oda", Bugun);

        Assert.Equal(2, olcut.KisiSayisi);
        Assert.Equal(2, sunucu.IstekSayisi);
    }

    [Fact]
    public async Task SinirDolduysaUyariVerilir() =>
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => Asistan("", HttpStatusCode.TooManyRequests).CozumleAsync("oda", Bugun));
}
