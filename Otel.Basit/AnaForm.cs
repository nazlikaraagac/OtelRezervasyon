using Otel.Core;

namespace Otel.Basit;

// Tablolarda gösterilecek satırlar.
public record OdaSatiri(int OdaNo, string Tip, int Kapasite, decimal GecelikFiyat, decimal ToplamTutar, Oda Kaynak);
public record RezervasyonSatiri(int OdaNo, string Misafir, DateTime Giris, DateTime Cikis, decimal Tutar, string Durum, Rezervasyon Kaynak);

public class AnaForm : Form
{
    private readonly RezervasyonServisi _servis;

    private readonly DateTimePicker _giris = new() { Width = 120, Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker _cikis = new() { Width = 120, Format = DateTimePickerFormat.Short };
    private readonly NumericUpDown _kisi = new() { Width = 60 };
    private readonly TextBox _adSoyad = new() { Width = 180 };
    private readonly TextBox _eposta = new() { Width = 200 };
    private readonly ComboBox _odeme = new() { Width = 100, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView _odaTablosu = TabloOlustur();
    private readonly DataGridView _rezTablosu = TabloOlustur();
    private readonly TextBox _cumle = new() { Width = 520, PlaceholderText = "Örn: yarından itibaren 3 gece, 2 kişi, geceliği 2000 TL altı" };
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(30) };

    // Listedeki odalar hangi tarihler için arandıysa rezervasyon da o tarihlere yapılır.
    private DateOnly _arananGiris;
    private DateOnly _arananCikis;

    public AnaForm(RezervasyonServisi servis)
    {
        _servis = servis;
        Text = "Otel Rezervasyon Sistemi";
        ClientSize = new Size(1000, 600);
        StartPosition = FormStartPosition.CenterScreen;

        Bicimlendir(_odaTablosu, "GecelikFiyat", "ToplamTutar");
        Bicimlendir(_rezTablosu, "Tutar");

        _giris.Value = DateTime.Today.AddDays(1);
        _cikis.Value = DateTime.Today.AddDays(3);
        _kisi.Minimum = 1;
        _kisi.Maximum = 4;
        _kisi.Value = 2;
        _odeme.Items.AddRange(new object[] { "Nakit", "Kart" });
        _odeme.SelectedIndex = 0;

        var aramaCubugu = Cubuk(DockStyle.Top,
            Etiket("Giriş"), _giris, Etiket("Çıkış"), _cikis, Etiket("Kişi"), _kisi,
            Dugme("Oda ara", () => OdaAra()));
        var sorDugmesi = new Button { Text = "Asistana sor", AutoSize = true };
        sorDugmesi.Click += async (_, _) => await AsistanaSor(sorDugmesi);
        var asistanCubugu = Cubuk(DockStyle.Top, Etiket("Asistan"), _cumle, sorDugmesi);
        var kayitCubugu = Cubuk(DockStyle.Bottom,
            Etiket("Ad soyad"), _adSoyad, Etiket("E-posta"), _eposta, Etiket("Ödeme"), _odeme,
            Dugme("Rezerve et", RezerveEt));
        var iptalCubugu = Cubuk(DockStyle.Bottom, Dugme("Seçili rezervasyonu iptal et", IptalEt));

        var sekmeler = new TabControl { Dock = DockStyle.Fill };
        var aramaSekmesi = new TabPage("Oda ara");
        var rezSekmesi = new TabPage("Rezervasyonlar");
        sekmeler.TabPages.AddRange(new[] { aramaSekmesi, rezSekmesi });
        // Fill olan kontrol önce eklenmeli.
        aramaSekmesi.Controls.AddRange(new Control[] { _odaTablosu, aramaCubugu, asistanCubugu, kayitCubugu });
        rezSekmesi.Controls.AddRange(new Control[] { _rezTablosu, iptalCubugu });
        Controls.Add(sekmeler);

        Load += (_, _) => { OdaAra(); RezervasyonlariYenile(); };
    }

    private async Task AsistanaSor(Button dugme)
    {
        dugme.Enabled = false;
        try
        {
            // Anahtar koda yazılmaz; Windows ortam değişkeninden okunur.
            var anahtar = Environment.GetEnvironmentVariable("GEMINI_API_KEY")
                          ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY", EnvironmentVariableTarget.User);
            if (string.IsNullOrWhiteSpace(anahtar))
                throw new InvalidOperationException("GEMINI_API_KEY ortam değişkeni bulunamadı.");

            var olcut = await new GeminiAsistani(_http, anahtar.Trim())
                .CozumleAsync(_cumle.Text, DateOnly.FromDateTime(DateTime.Today));

            _giris.Value = olcut.Giris.ToDateTime(TimeOnly.MinValue);
            _cikis.Value = olcut.Cikis.ToDateTime(TimeOnly.MinValue);
            _kisi.Value = olcut.KisiSayisi;
            OdaAra(olcut.EnFazlaGecelik);
            if (_odaTablosu.RowCount == 0)
                MessageBox.Show(this, "Bu ölçütlere uygun boş oda yok.", "Asistan");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            MessageBox.Show(this, ex.Message, "Uyarı");
        }
        finally
        {
            dugme.Enabled = true;
        }
    }

    private void OdaAra(decimal? enFazlaGecelik = null)
    {
        var giris = DateOnly.FromDateTime(_giris.Value);
        var cikis = DateOnly.FromDateTime(_cikis.Value);
        if (giris < DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Giriş tarihi geçmişte olamaz.");

        var gece = cikis.DayNumber - giris.DayNumber;
        _odaTablosu.DataSource = _servis.MusaitOdalar(giris, cikis, (int)_kisi.Value)
            .Where(o => enFazlaGecelik is null || o.GecelikFiyat <= enFazlaGecelik)
            .Select(o => new OdaSatiri(o.Numara, o is SuitOda ? "Suit" : "Standart", o.Kapasite,
                                       o.GecelikFiyat, o.UcretHesapla(gece), o))
            .ToList();
        _arananGiris = giris;
        _arananCikis = cikis;
    }

    private void RezerveEt()
    {
        if (_odaTablosu.CurrentRow?.DataBoundItem is not OdaSatiri satir)
            throw new InvalidOperationException("Önce listeden bir oda seçin.");

        var misafir = new Misafir(_adSoyad.Text, _eposta.Text);
        IOdemeYontemi odeme = _odeme.Text == "Kart" ? new SahteKartOdeme(50000m) : new NakitOdeme();
        var rez = _servis.RezervasyonYap(satir.Kaynak, misafir, _arananGiris, _arananCikis, odeme);

        MessageBox.Show(this, $"Oda {rez.Oda.Numara} ayrıldı. Tutar: {rez.Tutar:N0} TL", "Rezervasyon");
        _adSoyad.Text = "";
        _eposta.Text = "";
        OdaAra();
        RezervasyonlariYenile();
    }

    private void IptalEt()
    {
        if (_rezTablosu.CurrentRow?.DataBoundItem is not RezervasyonSatiri satir || satir.Kaynak.IptalEdildi)
            throw new InvalidOperationException("İptal edilecek aktif bir rezervasyon seçin.");

        var cevap = MessageBox.Show(this, $"Oda {satir.OdaNo} rezervasyonu iptal edilsin mi?",
                                        "İptal", MessageBoxButtons.YesNo);
        if (cevap != DialogResult.Yes) return;

        _servis.IptalEt(satir.Kaynak);
        RezervasyonlariYenile();
        OdaAra();
    }

    private void RezervasyonlariYenile()
    {
        _rezTablosu.DataSource = _servis.Rezervasyonlar
            .OrderBy(r => r.Giris)
            .Select(r => new RezervasyonSatiri(r.Oda.Numara, r.Misafir.AdSoyad,
                r.Giris.ToDateTime(TimeOnly.MinValue), r.Cikis.ToDateTime(TimeOnly.MinValue),
                r.Tutar, r.IptalEdildi ? "İptal" : "Aktif", r))
            .ToList();
    }

    private static DataGridView TabloOlustur() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        RowHeadersVisible = false
    };

    // Sütunlar veri bağlandıktan sonra oluştuğu için biçim bu olayda verilir.
    private static void Bicimlendir(DataGridView tablo, params string[] paraSutunlari)
    {
        tablo.DataBindingComplete += (_, _) =>
        {
            if (tablo.Columns["Kaynak"] is { } kaynak) kaynak.Visible = false;
            foreach (var ad in paraSutunlari)
                if (tablo.Columns[ad] is { } sutun)
                    sutun.DefaultCellStyle.Format = "#,##0 'TL'";
        };
    }

    private static FlowLayoutPanel Cubuk(DockStyle yer, params Control[] kontroller)
    {
        var panel = new FlowLayoutPanel { Dock = yer, AutoSize = true, Padding = new Padding(8) };
        panel.Controls.AddRange(kontroller);
        return panel;
    }

    private static Label Etiket(string metin) =>
        new() { Text = metin, AutoSize = true, Margin = new Padding(8, 6, 3, 0) };

    // Kullanıcı hataları tek yerde yakalanıp mesaj olarak gösterilir.
    private Button Dugme(string metin, Action islem)
    {
        var dugme = new Button { Text = metin, AutoSize = true };
        dugme.Click += (_, _) =>
        {
            try { islem(); }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                MessageBox.Show(this, ex.Message, "Uyarı");
            }
        };
        return dugme;
    }
}
