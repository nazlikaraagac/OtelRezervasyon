using Otel.Core;

var servis = new RezervasyonServisi(new BellekDeposu(new Oda[]
{
    new StandartOda(101, 1500m),
    new SuitOda(201, 4000m)
}));

var misafir = new Misafir("Deneme Misafir", "deneme@example.com");
var giris = new DateOnly(2027, 1, 10);
var cikis = new DateOnly(2027, 1, 15);

var oda = servis.MusaitOdalar(giris, cikis, 3).First();
var rez = servis.RezervasyonYap(oda, misafir, giris, cikis, new NakitOdeme());
Console.WriteLine($"Oda {rez.Oda.Numara}, {rez.GeceSayisi} gece, tutar: {rez.Tutar:N0} TL");

try
{
    servis.RezervasyonYap(oda, misafir, giris.AddDays(2), cikis.AddDays(2), new NakitOdeme());
    Console.WriteLine("HATA: çakışan rezervasyon kabul edildi!");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Beklenen red: {ex.Message}");
}

servis.IptalEt(rez);
Console.WriteLine($"İptalden sonra 3 kişilik müsait oda: {servis.MusaitOdalar(giris, cikis, 3).Count}");
