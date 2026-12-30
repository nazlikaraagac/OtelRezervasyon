using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using Otel.Core;

namespace Otel.Basit;

// Tablolarda gösterilecek satırlar.
public record OdaSatiri(int OdaNo, string Tip, int Kapasite, decimal GecelikFiyat, decimal ToplamTutar, Oda Kaynak);
public record RezervasyonSatiri(int OdaNo, string Misafir, DateTime Giris, DateTime Cikis, decimal Tutar, string Durum, Rezervasyon Kaynak);

public class AnaForm : XtraForm
{
    private readonly RezervasyonServisi _servis;

    private readonly DateEdit _giris = TarihKutusuOlustur();
    private readonly DateEdit _cikis = TarihKutusuOlustur();
    private readonly SpinEdit _kisi = new() { Width = 65 };
    private readonly TextEdit _adSoyad = new() { Width = 180 };
    private readonly TextEdit _eposta = new() { Width = 200 };
    private readonly ComboBoxEdit _odeme = new() { Width = 100 };
    private readonly GridControl _odaTablosu;
    private readonly GridView _odaView;
    private readonly GridControl _rezTablosu;
    private readonly GridView _rezView;
    private readonly TextEdit _cumle = new() { Width = 520 };
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(30) };

    // Listedeki odalar hangi tarihler için arandıysa rezervasyon da o tarihlere yapılır.
    private DateOnly _arananGiris;
    private DateOnly _arananCikis;

    public AnaForm(RezervasyonServisi servis)
    {
        _servis = servis;
        Text = "Otel Rezervasyon Sistemi";
        ClientSize = new Size(1040, 620);
        StartPosition = FormStartPosition.CenterScreen;

        (_odaTablosu, _odaView) = TabloOlustur(
            Sutun(nameof(OdaSatiri.OdaNo), "Oda No"),
            Sutun(nameof(OdaSatiri.Tip), "Tip"),
            Sutun(nameof(OdaSatiri.Kapasite), "Kapasite"),
            ParaSutunu(nameof(OdaSatiri.GecelikFiyat), "Gecelik Fiyat"),
            ParaSutunu(nameof(OdaSatiri.ToplamTutar), "Toplam Tutar"));

        (_rezTablosu, _rezView) = TabloOlustur(
            Sutun(nameof(RezervasyonSatiri.OdaNo), "Oda No"),
            Sutun(nameof(RezervasyonSatiri.Misafir), "Misafir"),
            TarihSutunu(nameof(RezervasyonSatiri.Giris), "Giriş"),
            TarihSutunu(nameof(RezervasyonSatiri.Cikis), "Çıkış"),
            ParaSutunu(nameof(RezervasyonSatiri.Tutar), "Tutar"),
            Sutun(nameof(RezervasyonSatiri.Durum), "Durum"));

        _giris.DateTime = DateTime.Today.AddDays(1);
        _cikis.DateTime = DateTime.Today.AddDays(3);
        _kisi.Properties.MinValue = 1;
        _kisi.Properties.MaxValue = 4;
        _kisi.Properties.IsFloatValue = false;
        _kisi.Properties.AllowNullInput = DefaultBoolean.False;
        _kisi.Value = 2;

        _odeme.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _odeme.Properties.Items.AddRange(new object[] { "Nakit", "Kart" });
        _odeme.SelectedIndex = 0;

        _cumle.Properties.NullValuePrompt = "Örn: yarından itibaren 3 gece, 2 kişi, geceliği 2000 TL altı";
        _cumle.Properties.NullValuePromptShowForEmptyValue = true;

        var aramaCubugu = Cubuk(DockStyle.Top,
            Etiket("Giriş"), _giris, Etiket("Çıkış"), _cikis, Etiket("Kişi"), _kisi,
            Dugme("Oda ara", () => OdaAra()));
        var sorDugmesi = new SimpleButton { Text = "Asistana sor", AutoSize = true };
        sorDugmesi.Click += async (_, _) => await AsistanaSor(sorDugmesi);
        var asistanCubugu = Cubuk(DockStyle.Top, Etiket("Asistan"), _cumle, sorDugmesi);
        var kayitCubugu = Cubuk(DockStyle.Bottom,
            Etiket("Ad soyad"), _adSoyad, Etiket("E-posta"), _eposta, Etiket("Ödeme"), _odeme,
            Dugme("Rezerve et", RezerveEt));
        var iptalCubugu = Cubuk(DockStyle.Bottom, Dugme("Seçili rezervasyonu iptal et", IptalEt));

        var sekmeler = new XtraTabControl { Dock = DockStyle.Fill };
        var aramaSekmesi = new XtraTabPage { Text = "Oda ara" };
        var rezSekmesi = new XtraTabPage { Text = "Rezervasyonlar" };
        sekmeler.TabPages.AddRange(new[] { aramaSekmesi, rezSekmesi });
        // Fill olan kontrol önce eklenmeli.
        aramaSekmesi.Controls.AddRange(new Control[] { _odaTablosu, aramaCubugu, asistanCubugu, kayitCubugu });
        rezSekmesi.Controls.AddRange(new Control[] { _rezTablosu, iptalCubugu });
        Controls.Add(sekmeler);

        Load += (_, _) => { OdaAra(); RezervasyonlariYenile(); };
    }

    private async Task AsistanaSor(SimpleButton dugme)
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

            _giris.DateTime = olcut.Giris.ToDateTime(TimeOnly.MinValue);
            _cikis.DateTime = olcut.Cikis.ToDateTime(TimeOnly.MinValue);
            _kisi.Value = olcut.KisiSayisi;
            OdaAra(olcut.EnFazlaGecelik);
            if (_odaView.DataRowCount == 0)
                XtraMessageBox.Show(this, "Bu ölçütlere uygun boş oda yok.", "Asistan");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            XtraMessageBox.Show(this, ex.Message, "Uyarı");
        }
        finally
        {
            dugme.Enabled = true;
        }
    }

    private void OdaAra(decimal? enFazlaGecelik = null)
    {
        var giris = DateOnly.FromDateTime(_giris.DateTime);
        var cikis = DateOnly.FromDateTime(_cikis.DateTime);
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
        if (_odaView.GetFocusedRow() is not OdaSatiri satir)
            throw new InvalidOperationException("Önce listeden bir oda seçin.");

        var misafir = new Misafir(_adSoyad.Text, _eposta.Text);
        IOdemeYontemi odeme = _odeme.Text == "Kart" ? new SahteKartOdeme(50000m) : new NakitOdeme();
        var rez = _servis.RezervasyonYap(satir.Kaynak, misafir, _arananGiris, _arananCikis, odeme);

        XtraMessageBox.Show(this, $"Oda {rez.Oda.Numara} ayrıldı. Tutar: {rez.Tutar:N0} TL", "Rezervasyon");
        _adSoyad.Text = "";
        _eposta.Text = "";
        OdaAra();
        RezervasyonlariYenile();
    }

    private void IptalEt()
    {
        if (_rezView.GetFocusedRow() is not RezervasyonSatiri satir || satir.Kaynak.IptalEdildi)
            throw new InvalidOperationException("İptal edilecek aktif bir rezervasyon seçin.");

        var cevap = XtraMessageBox.Show(this, $"Oda {satir.OdaNo} rezervasyonu iptal edilsin mi?",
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

    private static DateEdit TarihKutusuOlustur()
    {
        var tarih = new DateEdit { Width = 120 };
        tarih.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        tarih.Properties.DisplayFormat.FormatString = "d";
        tarih.Properties.EditMask = "d";
        tarih.Properties.AllowNullInput = DefaultBoolean.False;
        return tarih;
    }

    private static (GridControl Tablo, GridView Gorunum) TabloOlustur(params GridColumn[] sutunlar)
    {
        var tablo = new GridControl { Dock = DockStyle.Fill };
        var gorunum = new GridView(tablo)
        {
            FocusRectStyle = DrawFocusRectStyle.RowFullFocus
        };
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsBehavior.ReadOnly = true;
        gorunum.OptionsSelection.MultiSelect = false;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.ColumnAutoWidth = true;

        for (var i = 0; i < sutunlar.Length; i++)
            sutunlar[i].VisibleIndex = i;
        gorunum.Columns.AddRange(sutunlar);

        tablo.MainView = gorunum;
        tablo.ViewCollection.Add(gorunum);
        return (tablo, gorunum);
    }

    private static GridColumn Sutun(string alan, string baslik) => new()
    {
        FieldName = alan,
        Caption = baslik,
        Visible = true
    };

    private static GridColumn ParaSutunu(string alan, string baslik)
    {
        var sutun = Sutun(alan, baslik);
        sutun.DisplayFormat.FormatType = FormatType.Numeric;
        sutun.DisplayFormat.FormatString = "#,##0 'TL'";
        return sutun;
    }

    private static GridColumn TarihSutunu(string alan, string baslik)
    {
        var sutun = Sutun(alan, baslik);
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "d";
        return sutun;
    }

    private static StackPanel Cubuk(DockStyle yer, params Control[] kontroller)
    {
        var panel = new StackPanel
        {
            Dock = yer,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            LayoutDirection = StackPanelLayoutDirection.LeftToRight,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(8)
        };
        foreach (var kontrol in kontroller)
        {
            if (kontrol is not LabelControl)
                kontrol.Margin = new Padding(0, 0, 8, 0);
            panel.Controls.Add(kontrol);
        }
        return panel;
    }

    private static LabelControl Etiket(string metin) => new()
    {
        Text = metin,
        Margin = new Padding(4, 0, 6, 0)
    };

    // Kullanıcı hataları tek yerde yakalanıp mesaj olarak gösterilir.
    private SimpleButton Dugme(string metin, Action islem)
    {
        var dugme = new SimpleButton { Text = metin, AutoSize = true };
        dugme.Click += (_, _) =>
        {
            try { islem(); }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                XtraMessageBox.Show(this, ex.Message, "Uyarı");
            }
        };
        return dugme;
    }
}
