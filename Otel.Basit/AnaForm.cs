using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Animation;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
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
    private readonly SpinEdit _kisi = new() { Width = 72 };
    private readonly TextEdit _adSoyad = MetinKutusuOlustur(165, "Ad ve soyad");
    private readonly TextEdit _eposta = MetinKutusuOlustur(185, "ornek@eposta.com");
    private readonly ComboBoxEdit _odeme = new() { Width = 98 };
    private readonly TextEdit _cumle = MetinKutusuOlustur(400, "Örn: yarından itibaren 3 gece, 2 kişi, geceliği 2000 TL altı");

    private readonly GridControl _odaTablosu;
    private readonly GridView _odaView;
    private readonly GridControl _rezTablosu;
    private readonly GridView _rezView;

    private readonly NavigationFrame _sayfalar = new() { Dock = DockStyle.Fill };
    private readonly NavigationPage _aramaSayfasi = new();
    private readonly NavigationPage _rezSayfasi = new();

    private readonly SimpleButton _navOdaAra;
    private readonly SimpleButton _navRezervasyonlar;
    private readonly LabelControl _ustMusaitRozet = Tema.Rozet("0 Müsait Oda", Color.FromArgb(17, 94, 89), Color.White);
    private readonly LabelControl _ustRezRozet = Tema.Rozet("0 Aktif Rezervasyon", Color.FromArgb(120, 53, 15), Tema.KehribarAcik);
    private readonly LabelControl _geceRozeti = Tema.Rozet("2 Gece", Tema.TurkuazAcik, Tema.TurkuazKoyu);
    private readonly LabelControl _odaSayacRozeti = Tema.Rozet("0 oda", Tema.TurkuazAcik, Tema.TurkuazKoyu);
    private readonly LabelControl _seciliOdaRozeti = Tema.Rozet("Listeden bir oda seçin", Tema.ZumrutAcik, Tema.ZumrutKoyu);
    private readonly LabelControl _rezOzetRozeti = Tema.Rozet("0 Aktif • 0 İptal", Tema.MaviAcik, Tema.MaviKoyu);

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(30) };

    // Listedeki odalar hangi tarihler için arandıysa rezervasyon da o tarihlere yapılır.
    private DateOnly _arananGiris;
    private DateOnly _arananCikis;

    public AnaForm(RezervasyonServisi servis)
    {
        _servis = servis;
        Text = "Otel Rezervasyon Sistemi";
        ClientSize = new Size(1180, 720);
        MinimumSize = new Size(1100, 660);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.TuvalArkaPlan;

        (_odaTablosu, _odaView) = TabloOlustur(
            Sutun(nameof(OdaSatiri.OdaNo), "Oda No", 90),
            Sutun(nameof(OdaSatiri.Tip), "Tip", 120),
            Sutun(nameof(OdaSatiri.Kapasite), "Kapasite", 90),
            ParaSutunu(nameof(OdaSatiri.GecelikFiyat), "Gecelik Fiyat"),
            ParaSutunu(nameof(OdaSatiri.ToplamTutar), "Toplam Tutar"));

        _odaView.CustomDrawCell += (_, e) =>
        {
            if (e.Column.FieldName != nameof(OdaSatiri.Tip)) return;
            var tip = e.DisplayText;
            var suit = tip == "Suit";
            Tema.RozetHucresiCiz(e, suit ? "★ Suit" : "Standart",
                suit ? Tema.KehribarAcik : Tema.MaviAcik,
                suit ? Tema.KehribarKoyu : Tema.MaviKoyu);
        };
        _odaView.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName == nameof(OdaSatiri.ToplamTutar))
            {
                e.Appearance.ForeColor = Tema.ZumrutKoyu;
                e.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
        };
        _odaView.FocusedRowChanged += (_, _) => SeciliOdaRozetiniGuncelle();

        (_rezTablosu, _rezView) = TabloOlustur(
            Sutun(nameof(RezervasyonSatiri.OdaNo), "Oda No", 85),
            Sutun(nameof(RezervasyonSatiri.Misafir), "Misafir"),
            TarihSutunu(nameof(RezervasyonSatiri.Giris), "Giriş"),
            TarihSutunu(nameof(RezervasyonSatiri.Cikis), "Çıkış"),
            ParaSutunu(nameof(RezervasyonSatiri.Tutar), "Tutar"),
            Sutun(nameof(RezervasyonSatiri.Durum), "Durum", 110));

        _rezView.CustomDrawCell += (_, e) =>
        {
            if (e.Column.FieldName != nameof(RezervasyonSatiri.Durum)) return;
            var aktif = e.DisplayText == "Aktif";
            Tema.RozetHucresiCiz(e, aktif ? "● Aktif" : "✕ İptal",
                aktif ? Tema.ZumrutAcik : Tema.MercanAcik,
                aktif ? Tema.ZumrutKoyu : Tema.MercanKoyu);
        };
        _rezView.RowStyle += (_, e) =>
        {
            if (_rezView.GetRow(e.RowHandle) is RezervasyonSatiri r && r.Kaynak.IptalEdildi)
                e.Appearance.ForeColor = Tema.IkincilYazi;
        };

        _giris.DateTime = DateTime.Today.AddDays(1);
        _cikis.DateTime = DateTime.Today.AddDays(3);
        _giris.EditValueChanged += (_, _) => GeceRozetiniGuncelle();
        _cikis.EditValueChanged += (_, _) => GeceRozetiniGuncelle();

        _kisi.Properties.MinValue = 1;
        _kisi.Properties.MaxValue = 4;
        _kisi.Properties.IsFloatValue = false;
        _kisi.Properties.AllowNullInput = DefaultBoolean.False;
        _kisi.Value = 2;

        _odeme.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        _odeme.Properties.Items.AddRange(new object[] { "Nakit", "Kart" });
        _odeme.SelectedIndex = 0;

        _navOdaAra = MenuDugmesi("Oda Ara & Rezerve Et", Tema.OdaAraIkonu, () => SayfaSec(0));
        _navRezervasyonlar = MenuDugmesi("Rezervasyonlar", Tema.TakvimIkonu, () => SayfaSec(1));

        var ustBaslik = BaslikPaneliOlustur();
        var yanMenu = YanMenuOlustur();

        _sayfalar.AllowTransitionAnimation = DefaultBoolean.True;
        _sayfalar.TransitionType = Transitions.Fade;
        _aramaSayfasi.BackColor = Tema.TuvalArkaPlan;
        _rezSayfasi.BackColor = Tema.TuvalArkaPlan;
        _aramaSayfasi.Controls.Add(OdaAraIcerigiOlustur());
        _rezSayfasi.Controls.Add(RezervasyonlarIcerigiOlustur());
        _sayfalar.Pages.AddRange(new[] { _aramaSayfasi, _rezSayfasi });

        var anaAlan = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.TuvalArkaPlan,
            Padding = new Padding(16)
        };
        anaAlan.Controls.Add(_sayfalar);

        Controls.AddRange(new Control[] { anaAlan, yanMenu, ustBaslik });
        SayfaSec(0);

        Load += (_, _) =>
        {
            GeceRozetiniGuncelle();
            OdaAra();
            RezervasyonlariYenile();
        };
    }

    private Panel BaslikPaneliOlustur()
    {
        var baslik = new GradientPanel
        {
            Dock = DockStyle.Top,
            Height = 78,
            Padding = new Padding(20, 12, 20, 14)
        };
        baslik.Paint += (_, e) =>
        {
            var ikonAlani = new Rectangle(20, 19, 36, 36);
            using var ikonKutu = Tema.YuvarlakYol(ikonAlani, 8);
            using var ikonArka = new SolidBrush(Color.FromArgb(40, Color.White));
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillPath(ikonArka, ikonKutu);
            using var bmp = Tema.OtelIkonu.Render(new Size(22, 22), null);
            e.Graphics.DrawImage(bmp, 27, 26);
        };

        var baslikMetni = new LabelControl
        {
            Text = "Otel Rezervasyon Sistemi",
            Location = new Point(68, 15),
            BackColor = Color.Transparent,
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        baslikMetni.Appearance.Font = new Font("Segoe UI", 14.5f, FontStyle.Bold);
        baslikMetni.Appearance.ForeColor = Color.White;
        baslikMetni.Appearance.Options.UseFont = true;
        baslikMetni.Appearance.Options.UseForeColor = true;

        var altMetin = new LabelControl
        {
            Text = "Akıllı oda arama, anlık müsaitlik ve rezervasyon yönetimi",
            Location = new Point(69, 44),
            BackColor = Color.Transparent,
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        altMetin.Appearance.Font = new Font("Segoe UI", 9f);
        altMetin.Appearance.ForeColor = Tema.TurkuazAcik;
        altMetin.Appearance.Options.UseFont = true;
        altMetin.Appearance.Options.UseForeColor = true;

        var rozetKutusu = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 12, 0, 0)
        };
        _ustMusaitRozet.Margin = new Padding(0, 0, 10, 0);
        rozetKutusu.Controls.AddRange(new Control[] { _ustMusaitRozet, _ustRezRozet });

        baslik.Controls.AddRange(new Control[] { baslikMetni, altMetin, rozetKutusu });
        return baslik;
    }

    private sealed class GradientPanel : Panel
    {
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientRectangle.Width <= 0 || ClientRectangle.Height <= 0) return;
            using var firca = new LinearGradientBrush(ClientRectangle, Tema.BaslikSol, Tema.BaslikSag, 0f);
            e.Graphics.FillRectangle(firca, ClientRectangle);
            using var altin = new SolidBrush(Tema.AltinVurgu);
            e.Graphics.FillRectangle(altin, 0, Height - 3, Width, 3);
        }
    }

    private Panel YanMenuOlustur()
    {
        var menu = new Panel
        {
            Dock = DockStyle.Left,
            Width = 228,
            BackColor = Tema.YanMenuArkaPlan,
            Padding = new Padding(14, 18, 14, 14)
        };

        var bolum = new LabelControl
        {
            Text = "MENÜ",
            Dock = DockStyle.Top,
            Height = 24
        };
        bolum.Appearance.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
        bolum.Appearance.ForeColor = Tema.IkincilYazi;
        bolum.Appearance.Options.UseFont = true;
        bolum.Appearance.Options.UseForeColor = true;

        var araBosluk = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Tema.YanMenuArkaPlan };

        var bilgiKutu = new PanelControl
        {
            Dock = DockStyle.Bottom,
            Height = 114,
            BorderStyle = BorderStyles.NoBorder,
            Padding = new Padding(12)
        };
        bilgiKutu.Appearance.BackColor = Tema.YanMenuVurgu;
        bilgiKutu.Appearance.Options.UseBackColor = true;
        bilgiKutu.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, bilgiKutu.Width - 1, bilgiKutu.Height - 1);
            using var yol = Tema.YuvarlakYol(r, 8);
            using var firca = new SolidBrush(Tema.YanMenuVurgu);
            e.Graphics.FillPath(firca, yol);
        };

        var bilgiBaslik = new LabelControl { Text = "★ Otel İpuçları", Dock = DockStyle.Top, Height = 24 };
        bilgiBaslik.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        bilgiBaslik.Appearance.ForeColor = Tema.AltinVurgu;
        bilgiBaslik.Appearance.Options.UseFont = true;
        bilgiBaslik.Appearance.Options.UseForeColor = true;

        var bilgiDetay = new LabelControl
        {
            Text = "• Standart Oda: 2 kişi\n• Suit Oda: 4 kişi\n• Suit 5+ geceye %10 indirim",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        bilgiDetay.Appearance.Font = new Font("Segoe UI", 8.5f);
        bilgiDetay.Appearance.ForeColor = Tema.YanMenuYazi;
        bilgiDetay.Appearance.Options.UseFont = true;
        bilgiDetay.Appearance.Options.UseForeColor = true;
        bilgiKutu.Controls.AddRange(new Control[] { bilgiDetay, bilgiBaslik });

        menu.Controls.AddRange(new Control[] { _navRezervasyonlar, araBosluk, _navOdaAra, bolum, bilgiKutu });
        return menu;
    }

    private Control OdaAraIcerigiOlustur()
    {
        var kok = new Panel { Dock = DockStyle.Fill, BackColor = Tema.TuvalArkaPlan };

        // 1. Yapay Zeka Asistan Kartı
        var asistanKart = Tema.KartOlustur(Tema.YapayZeka, Tema.YapayZekaArka);
        asistanKart.Dock = DockStyle.Top;
        asistanKart.Height = 98;
        asistanKart.Padding = new Padding(16, 14, 16, 14);

        var asistanBaslik = KartBasligi("Yapay Zeka Oda Asistanı", Tema.YapayZekaKoyu,
            "Doğal dille arayın — Gemini tarih ve kişi ölçütlerini otomatik doldurur");
        var sorDugmesi = Tema.RenkliDugme("Asistana Sor", Tema.YapayZeka, Tema.YapayZekaKoyu, Tema.YildizIkonu, 150);
        sorDugmesi.Dock = DockStyle.Right;
        sorDugmesi.Click += async (_, _) => await AsistanaSor(sorDugmesi);

        var asistanSatir = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 6, 0, 0) };
        var dugmeBosluk = new Panel { Dock = DockStyle.Right, Width = 10, BackColor = Color.Transparent };
        _cumle.Dock = DockStyle.Fill;
        asistanSatir.Controls.AddRange(new Control[] { _cumle, dugmeBosluk, sorDugmesi });
        asistanKart.Controls.AddRange(new Control[] { asistanSatir, asistanBaslik });

        // 2. Tarih ve Kişi Filtresi Kartı
        var aramaKart = Tema.KartOlustur(Tema.Turkuaz);
        aramaKart.Dock = DockStyle.Top;
        aramaKart.Height = 96;
        aramaKart.Padding = new Padding(16, 14, 16, 12);

        var aramaBaslik = KartBasligi("Tarih ve Kapasite Filtresi", Tema.TurkuazKoyu);
        var aramaDugmesi = Dugme("Oda Ara", Tema.Turkuaz, Tema.TurkuazKoyu, Tema.OdaAraIkonu, () => OdaAra(), 125);
        var aramaSatir = YataySatir(
            Etiket("Giriş"), _giris,
            Etiket("Çıkış"), _cikis,
            Etiket("Kişi"), _kisi,
            _geceRozeti,
            aramaDugmesi);
        aramaKart.Controls.AddRange(new Control[] { aramaSatir, aramaBaslik });

        // 3. Müsait Odalar Tablo Kartı
        var odaKart = Tema.KartOlustur(Tema.Turkuaz, Tema.KartArkaPlan, 0);
        odaKart.Dock = DockStyle.Fill;
        odaKart.Padding = new Padding(16, 12, 16, 14);

        var odaUst = new Panel { Dock = DockStyle.Top, Height = 36, BackColor = Color.Transparent };
        var odaBaslik = new LabelControl { Text = "Müsait Odalar", Dock = DockStyle.Left, AutoSizeMode = LabelAutoSizeMode.Horizontal };
        odaBaslik.Appearance.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        odaBaslik.Appearance.ForeColor = Tema.KoyuYazi;
        odaBaslik.Appearance.Options.UseFont = true;
        odaBaslik.Appearance.Options.UseForeColor = true;

        var rozetSatir = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            BackColor = Color.Transparent,
            WrapContents = false
        };
        var indirimRozeti = Tema.Rozet("★ Suit 5+ gece %10 indirim", Tema.KehribarAcik, Tema.KehribarKoyu);
        _odaSayacRozeti.Margin = new Padding(0, 0, 8, 0);
        rozetSatir.Controls.AddRange(new Control[] { _odaSayacRozeti, indirimRozeti });
        odaUst.Controls.AddRange(new Control[] { rozetSatir, odaBaslik });

        var tabloKapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0), BackColor = Color.Transparent };
        tabloKapsayici.Controls.Add(_odaTablosu);
        odaKart.Controls.AddRange(new Control[] { tabloKapsayici, odaUst });

        // 4. Rezervasyon Onay Kartı
        var kayitKart = Tema.KartOlustur(Tema.Zumrut);
        kayitKart.Dock = DockStyle.Bottom;
        kayitKart.Height = 104;
        kayitKart.Padding = new Padding(16, 14, 16, 12);

        var kayitUst = new Panel { Dock = DockStyle.Top, Height = 28, BackColor = Color.Transparent };
        var kayitBaslik = new LabelControl { Text = "Rezervasyon Bilgileri", Dock = DockStyle.Left, AutoSizeMode = LabelAutoSizeMode.Horizontal };
        kayitBaslik.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        kayitBaslik.Appearance.ForeColor = Tema.ZumrutKoyu;
        kayitBaslik.Appearance.Options.UseFont = true;
        kayitBaslik.Appearance.Options.UseForeColor = true;
        _seciliOdaRozeti.Dock = DockStyle.Right;
        kayitUst.Controls.AddRange(new Control[] { _seciliOdaRozeti, kayitBaslik });

        var rezDugmesi = Dugme("Rezerve Et", Tema.Zumrut, Tema.ZumrutKoyu, Tema.OnayIkonu, RezerveEt, 138);
        var kayitSatir = YataySatir(
            Etiket("Ad Soyad"), _adSoyad,
            Etiket("E-posta"), _eposta,
            Etiket("Ödeme"), _odeme,
            rezDugmesi);
        kayitKart.Controls.AddRange(new Control[] { kayitSatir, kayitUst });

        kok.Controls.AddRange(new Control[]
        {
            odaKart,
            Bosluk(DockStyle.Top, 12),
            aramaKart,
            Bosluk(DockStyle.Top, 12),
            asistanKart,
            Bosluk(DockStyle.Bottom, 12),
            kayitKart
        });
        return kok;
    }

    private Control RezervasyonlarIcerigiOlustur()
    {
        var kok = new Panel { Dock = DockStyle.Fill, BackColor = Tema.TuvalArkaPlan };

        var ustKart = Tema.KartOlustur(Tema.Mercan);
        ustKart.Dock = DockStyle.Top;
        ustKart.Height = 76;
        ustKart.Padding = new Padding(16, 16, 16, 12);

        var sol = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            AutoSize = true,
            BackColor = Color.Transparent,
            WrapContents = false,
            Padding = new Padding(0, 4, 0, 0)
        };
        var baslik = new LabelControl { Text = "Rezervasyon Listesi", Margin = new Padding(0, 3, 12, 0) };
        baslik.Appearance.Font = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        baslik.Appearance.ForeColor = Tema.KoyuYazi;
        baslik.Appearance.Options.UseFont = true;
        baslik.Appearance.Options.UseForeColor = true;
        sol.Controls.AddRange(new Control[] { baslik, _rezOzetRozeti });

        var iptalDugmesi = Dugme("Seçili Rezervasyonu İptal Et", Tema.Mercan, Tema.MercanKoyu, Tema.IptalIkonu, IptalEt, 235);
        iptalDugmesi.Dock = DockStyle.Right;
        ustKart.Controls.AddRange(new Control[] { iptalDugmesi, sol });

        var tabloKart = Tema.KartOlustur(Tema.BaslikSag, Tema.KartArkaPlan, 0);
        tabloKart.Dock = DockStyle.Fill;
        tabloKart.Padding = new Padding(16);
        tabloKart.Controls.Add(_rezTablosu);

        kok.Controls.AddRange(new Control[] { tabloKart, Bosluk(DockStyle.Top, 12), ustKart });
        return kok;
    }

    private void SayfaSec(int indeks)
    {
        _sayfalar.SelectedPage = indeks == 0 ? _aramaSayfasi : _rezSayfasi;
        NavigasyonStili(_navOdaAra, indeks == 0);
        NavigasyonStili(_navRezervasyonlar, indeks == 1);
    }

    private static void NavigasyonStili(SimpleButton dugme, bool secili)
    {
        dugme.Appearance.BackColor = secili ? Tema.Turkuaz : Tema.YanMenuArkaPlan;
        dugme.Appearance.ForeColor = secili ? Color.White : Tema.YanMenuYazi;
        dugme.Appearance.Font = new Font("Segoe UI", 9.5f, secili ? FontStyle.Bold : FontStyle.Regular);
        dugme.AppearanceHovered.BackColor = secili ? Tema.Turkuaz : Tema.YanMenuVurgu;
        dugme.AppearanceHovered.ForeColor = Color.White;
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
        var odalar = _servis.MusaitOdalar(giris, cikis, (int)_kisi.Value)
            .Where(o => enFazlaGecelik is null || o.GecelikFiyat <= enFazlaGecelik)
            .Select(o => new OdaSatiri(o.Numara, o is SuitOda ? "Suit" : "Standart", o.Kapasite,
                                       o.GecelikFiyat, o.UcretHesapla(gece), o))
            .ToList();

        _odaTablosu.DataSource = odalar;
        _arananGiris = giris;
        _arananCikis = cikis;
        _odaSayacRozeti.Text = $"  {odalar.Count} oda  ";
        _ustMusaitRozet.Text = $"  {odalar.Count} Müsait Oda  ";
        SeciliOdaRozetiniGuncelle();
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
        var liste = _servis.Rezervasyonlar
            .OrderBy(r => r.Giris)
            .Select(r => new RezervasyonSatiri(r.Oda.Numara, r.Misafir.AdSoyad,
                r.Giris.ToDateTime(TimeOnly.MinValue), r.Cikis.ToDateTime(TimeOnly.MinValue),
                r.Tutar, r.IptalEdildi ? "İptal" : "Aktif", r))
            .ToList();

        _rezTablosu.DataSource = liste;
        var aktif = liste.Count(r => !r.Kaynak.IptalEdildi);
        var iptal = liste.Count - aktif;
        _ustRezRozet.Text = $"  {aktif} Aktif Rezervasyon  ";
        _rezOzetRozeti.Text = $"  {aktif} Aktif • {iptal} İptal  ";
    }

    private void GeceRozetiniGuncelle()
    {
        var gece = DateOnly.FromDateTime(_cikis.DateTime).DayNumber - DateOnly.FromDateTime(_giris.DateTime).DayNumber;
        _geceRozeti.Text = gece > 0 ? $"  {gece} Gece  " : "  Geçersiz tarih  ";
    }

    private void SeciliOdaRozetiniGuncelle()
    {
        _seciliOdaRozeti.Text = _odaView.GetFocusedRow() is OdaSatiri s
            ? $"  Seçili: Oda {s.OdaNo} ({s.Tip}) • {s.ToplamTutar:N0} TL  "
            : "  Listeden bir oda seçin  ";
    }

    private static DateEdit TarihKutusuOlustur()
    {
        var tarih = new DateEdit { Width = 132 };
        tarih.Properties.DisplayFormat.FormatType = FormatType.DateTime;
        tarih.Properties.DisplayFormat.FormatString = "d";
        tarih.Properties.EditMask = "d";
        tarih.Properties.AllowNullInput = DefaultBoolean.False;
        return tarih;
    }

    private static TextEdit MetinKutusuOlustur(int genislik, string ipucu)
    {
        var kutu = new TextEdit { Width = genislik };
        kutu.Properties.NullValuePrompt = ipucu;
        kutu.Properties.NullValuePromptShowForEmptyValue = true;
        return kutu;
    }

    private static (GridControl Tablo, GridView Gorunum) TabloOlustur(params GridColumn[] sutunlar)
    {
        var tablo = new GridControl { Dock = DockStyle.Fill };
        var gorunum = new GridView(tablo)
        {
            FocusRectStyle = DrawFocusRectStyle.RowFullFocus,
            RowHeight = 40,
            ColumnPanelRowHeight = 36
        };
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsBehavior.ReadOnly = true;
        gorunum.OptionsSelection.MultiSelect = false;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.ShowDetailButtons = false;
        gorunum.OptionsView.ColumnAutoWidth = true;
        gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        gorunum.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
        gorunum.OptionsView.EnableAppearanceEvenRow = true;

        gorunum.Appearance.HeaderPanel.BackColor = Color.FromArgb(241, 245, 249);
        gorunum.Appearance.HeaderPanel.ForeColor = Color.FromArgb(51, 65, 85);
        gorunum.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        gorunum.Appearance.HeaderPanel.Options.UseBackColor = true;
        gorunum.Appearance.HeaderPanel.Options.UseForeColor = true;
        gorunum.Appearance.HeaderPanel.Options.UseFont = true;

        gorunum.Appearance.EvenRow.BackColor = Color.FromArgb(248, 250, 252);
        gorunum.Appearance.EvenRow.Options.UseBackColor = true;

        gorunum.Appearance.FocusedRow.BackColor = Tema.TurkuazAcik;
        gorunum.Appearance.FocusedRow.ForeColor = Tema.TurkuazKoyu;
        gorunum.Appearance.FocusedRow.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        gorunum.Appearance.FocusedRow.Options.UseBackColor = true;
        gorunum.Appearance.FocusedRow.Options.UseForeColor = true;
        gorunum.Appearance.FocusedRow.Options.UseFont = true;

        gorunum.Appearance.HideSelectionRow.BackColor = Tema.TurkuazAcik;
        gorunum.Appearance.HideSelectionRow.ForeColor = Tema.TurkuazKoyu;
        gorunum.Appearance.HideSelectionRow.Options.UseBackColor = true;
        gorunum.Appearance.HideSelectionRow.Options.UseForeColor = true;

        for (var i = 0; i < sutunlar.Length; i++)
            sutunlar[i].VisibleIndex = i;
        gorunum.Columns.AddRange(sutunlar);

        tablo.MainView = gorunum;
        tablo.ViewCollection.Add(gorunum);
        return (tablo, gorunum);
    }

    private static GridColumn Sutun(string alan, string baslik, int genislik = 0)
    {
        var sutun = new GridColumn
        {
            FieldName = alan,
            Caption = baslik,
            Visible = true
        };
        if (genislik > 0) sutun.Width = genislik;
        return sutun;
    }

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

    private static SimpleButton MenuDugmesi(string metin, SvgImage ikon, Action tiklaninca)
    {
        var dugme = Tema.RenkliDugme(metin, Tema.YanMenuArkaPlan, Tema.YanMenuVurgu, ikon);
        dugme.Dock = DockStyle.Top;
        dugme.Height = 44;
        dugme.Appearance.TextOptions.HAlignment = HorzAlignment.Near;
        dugme.Padding = new Padding(10, 0, 10, 0);
        dugme.Click += (_, _) => tiklaninca();
        return dugme;
    }

    private static LabelControl KartBasligi(string metin, Color renk, string? altYazi = null)
    {
        var etiket = new LabelControl
        {
            Text = altYazi is null ? metin : $"{metin}   —   {altYazi}",
            Dock = DockStyle.Top,
            Height = 24
        };
        etiket.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.Options.UseFont = true;
        etiket.Appearance.Options.UseForeColor = true;
        return etiket;
    }

    private static FlowLayoutPanel YataySatir(params Control[] kontroller)
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 6, 0, 0)
        };
        foreach (var kontrol in kontroller)
        {
            if (kontrol is not LabelControl)
                kontrol.Margin = new Padding(0, 0, 12, 0);
            panel.Controls.Add(kontrol);
        }
        return panel;
    }

    private static Panel Bosluk(DockStyle yer, int boyut) => new()
    {
        Dock = yer,
        Height = boyut,
        Width = boyut,
        BackColor = Tema.TuvalArkaPlan
    };

    private static LabelControl Etiket(string metin)
    {
        var etiket = new LabelControl
        {
            Text = metin,
            Margin = new Padding(0, 7, 6, 0)
        };
        etiket.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        etiket.Appearance.ForeColor = Color.FromArgb(71, 85, 105);
        etiket.Appearance.Options.UseFont = true;
        etiket.Appearance.Options.UseForeColor = true;
        return etiket;
    }

    // Kullanıcı hataları tek yerde yakalanıp mesaj olarak gösterilir.
    private SimpleButton Dugme(string metin, Color arka, Color uzerinde, SvgImage ikon, Action islem, int genislik = 0)
    {
        var dugme = Tema.RenkliDugme(metin, arka, uzerinde, ikon, genislik);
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
