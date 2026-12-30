# Otel Rezervasyon Otomasyonu

**Fırat Üniversitesi — Teknoloji Fakültesi — Yazılım Mühendisliği Bölümü**  
**YMH219 Nesne Tabanlı Programlama** dersi dönem sonu projesi (C#, .NET 10, DevExpress WinForms 26.2, Entity Framework Core + SQLite, Google Gemini API).

- **Proje Raporu (PDF):** [docs/OtelRezervasyon_ProjeRaporu.pdf](docs/OtelRezervasyon_ProjeRaporu.pdf)

## Projeler
- `Otel.Core`: Oda hiyerarşisi (`StandartOda`, `DeluxeOda`, `AileOdasi`, `SuitOda`), `Misafir`, `Rezervasyon`, `EkstraHarcama`, `IOdemeYontemi`, `IOtelDeposu`, `RezervasyonServisi` ve `GeminiAsistani`
- `Otel.Data`: Entity Framework Core 10 ile SQLite kalıcılığı, TPH kalıtım haritalaması ve otomatik şema yükseltme
- `Otel.Basit`: DevExpress 26.2 WinForms arayüzü (Açık / Koyu tema geçişli, KPI & grafikli Dashboard, Oda Yönetimi, Yapay Zeka Asistanı, Check-in/Check-out, Ekstra Harcamalar & Fatura, Misafir Rehberi)
- `Otel.Testler`: 23 adet xUnit birim ve entegrasyon testi
- `Otel.Deneme`: Konsol deneme programı

## Ekran Görüntüleri

### Özet Panel (Açık Tema & Koyu Tema)
![Özet Panel](docs/ekran-goruntuleri/01_ozet_panel.png)
![Koyu Tema](docs/ekran-goruntuleri/07_koyu_tema.png)

### Oda Ara & Rezerve Et
![Oda Ara](docs/ekran-goruntuleri/02_oda_ara.png)

### Oda Yönetimi
![Oda Yönetimi](docs/ekran-goruntuleri/03_oda_yonetimi.png)

### Yapay Zeka Oda Asistanı (Gemini API)
![Yapay Zeka Asistanı](docs/ekran-goruntuleri/04_yapay_zeka_asistani.png)

### Rezervasyonlar, Check-in/Check-out & Ekstra Harcamalar
![Rezervasyonlar](docs/ekran-goruntuleri/05_rezervasyonlar.png)

### Misafir Rehberi & Konaklama Geçmişi
![Misafirler](docs/ekran-goruntuleri/06_misafirler.png)

## Çalıştırma
1. `Basit.sln` dosyasını Visual Studio'da açın, `Otel.Basit` başlangıç projesiyken **F5**'e basın.
2. Yapay zeka asistanı için `GEMINI_API_KEY` Windows ortam değişkeninin tanımlı olması gerekir.
3. Testleri çalıştırmak için: `dotnet test Testler.sln`
