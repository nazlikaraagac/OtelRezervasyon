using Microsoft.EntityFrameworkCore;
using Otel.Core;

namespace Otel.Data;

public class OtelDbContext : DbContext
{
    private readonly string _dosyaYolu;

    public OtelDbContext(string dosyaYolu) => _dosyaYolu = dosyaYolu;

    public DbSet<Oda> Odalar => Set<Oda>();
    public DbSet<Misafir> Misafirler => Set<Misafir>();
    public DbSet<Rezervasyon> Rezervasyonlar => Set<Rezervasyon>();
    public DbSet<EkstraHarcama> EkstraHarcamalar => Set<EkstraHarcama>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite($"Data Source={_dosyaYolu}");

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Oda>(oda =>
        {
            oda.HasKey(o => o.Numara);
            oda.Property(o => o.Numara).ValueGeneratedNever();
            oda.Property(o => o.GecelikFiyat);
            oda.Property(o => o.Kat);
            oda.Property(o => o.Ozellikler);
            oda.Property(o => o.Durum);
            oda.Ignore(o => o.Kapasite);
            oda.Ignore(o => o.TipAdi);
            // Tek tabloda oda tipleri; "Tip" sütunu ayırır.
            oda.HasDiscriminator<string>("Tip")
               .HasValue<StandartOda>("Standart")
               .HasValue<DeluxeOda>("Deluxe")
               .HasValue<AileOdasi>("Aile")
               .HasValue<SuitOda>("Suit");
        });

        model.Entity<Misafir>(misafir =>
        {
            misafir.ToTable("Misafir");
            misafir.HasKey(m => m.Id);
            misafir.Property(m => m.AdSoyad);
            misafir.Property(m => m.Eposta);
            misafir.Property(m => m.Telefon);
            misafir.Property(m => m.TcKimlik);
            misafir.Property(m => m.Notlar);
        });

        model.Entity<EkstraHarcama>(ekstra =>
        {
            ekstra.HasKey(e => e.Id);
            ekstra.Property(e => e.Aciklama);
            ekstra.Property(e => e.Tutar);
            ekstra.Property(e => e.Tarih);
        });

        model.Entity<Rezervasyon>(rez =>
        {
            rez.HasKey(r => r.Id);
            rez.Property(r => r.Giris);
            rez.Property(r => r.Cikis);
            rez.Property(r => r.IptalEdildi);
            rez.Property(r => r.Durum);
            rez.Ignore(r => r.GeceSayisi);
            rez.Ignore(r => r.KonaklamaTutari);
            rez.Ignore(r => r.EkstraToplam);
            rez.Ignore(r => r.Tutar);
            rez.HasOne(r => r.Oda).WithMany().HasForeignKey("OdaNumara").IsRequired();
            rez.HasOne(r => r.Misafir).WithMany().HasForeignKey("MisafirId").IsRequired();
            rez.HasMany(r => r.Ekstralar).WithOne().HasForeignKey("RezervasyonId").OnDelete(DeleteBehavior.Cascade);
        });
    }
}
