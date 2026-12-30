# Otel Rezervasyon Sistemi

Nesne tabanlı programlama dersi dönem sonu projesi (C#, .NET 10).

## Projeler
- `Otel.Core`: oda, misafir, ödeme, rezervasyon sınıfları ve servis
- `Otel.Data`: Entity Framework Core ile SQLite kaydı
- `Otel.Basit`: standart WinForms arayüzü (geçici; DevExpress arayüzü lisans alınınca eklenecek)
- `Otel.Testler`: xUnit testleri
- `Otel.Deneme`: konsol deneme programı

## Çalıştırma
`Basit.sln` dosyasını Visual Studio'da açın, `Otel.Basit` başlangıç projesiyken F5'e basın.

## Durum
Asistan, "Oda ara" sekmesindeki cümleyi Gemini API ile arama ölçütlerine çevirir. Rezervasyonu kullanıcı onaylar.
`GEMINI_API_KEY` ortam değişkeni gerekir.
