using Microsoft.EntityFrameworkCore;
using Otel.Core;

namespace Otel.Data;

public class OtelDbContext : DbContext
{
    private readonly string _dosyaYolu;

    public OtelDbContext(string dosyaYolu) => _dosyaYolu = dosyaYolu;

    public DbSet<Oda> Odalar => Set<Oda>();
    public DbSet<Rezervasyon> Rezervasyonlar => Set<Rezervasyon>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite($"Data Source={_dosyaYolu}");

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Oda>(oda =>
        {
            oda.HasKey(o => o.Numara);
            oda.Property(o => o.Numara).ValueGeneratedNever();
            oda.Property(o => o.GecelikFiyat);
            oda.Ignore(o => o.Kapasite);
            // Tek tabloda iki oda tipi; "Tip" sütunu ayırır.
            oda.HasDiscriminator<string>("Tip")
               .HasValue<StandartOda>("Standart")
               .HasValue<SuitOda>("Suit");
        });

        model.Entity<Misafir>(misafir =>
        {
            misafir.HasKey(m => m.Id);
            misafir.Property(m => m.AdSoyad);
            misafir.Property(m => m.Eposta);
        });

        model.Entity<Rezervasyon>(rez =>
        {
            rez.HasKey(r => r.Id);
            rez.Property(r => r.Giris);
            rez.Property(r => r.Cikis);
            rez.Property(r => r.IptalEdildi);
            rez.Ignore(r => r.GeceSayisi);
            rez.Ignore(r => r.Tutar);
            rez.HasOne(r => r.Oda).WithMany().HasForeignKey("OdaNumara").IsRequired();
            rez.HasOne(r => r.Misafir).WithMany().HasForeignKey("MisafirId").IsRequired();
        });
    }
}
