using Microsoft.EntityFrameworkCore;
using Otel.Core;

namespace Otel.Data;

public sealed class SqliteDeposu : IOtelDeposu, IDisposable
{
    private readonly OtelDbContext _db;

    public SqliteDeposu(string dosyaYolu)
    {
        _db = new OtelDbContext(dosyaYolu);
        _db.Database.EnsureCreated();
        OrnekOdalariEkle();
    }

    public IReadOnlyList<Oda> Odalar() => _db.Odalar.ToList();

    public IReadOnlyList<Rezervasyon> Rezervasyonlar() =>
        _db.Rezervasyonlar.Include(r => r.Oda).Include(r => r.Misafir).ToList();

    public void Ekle(Rezervasyon rezervasyon) => _db.Rezervasyonlar.Add(rezervasyon);

    public void Kaydet() => _db.SaveChanges();

    public void Dispose() => _db.Dispose();

    private void OrnekOdalariEkle()
    {
        if (_db.Odalar.Any()) return;

        _db.Odalar.AddRange(
            new StandartOda(101, 1500m),
            new StandartOda(102, 1500m),
            new StandartOda(103, 1750m),
            new SuitOda(201, 4000m),
            new SuitOda(202, 4500m));
        _db.SaveChanges();
    }
}
