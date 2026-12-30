using System.Drawing.Drawing2D;
using System.Net.Http;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Animation;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using Otel.Core;

namespace Otel.Basit;

// Tablolarda gösterilecek satırlar.
public record OdaSatiri(int OdaNo, string Tip, int Kat, int Kapasite, string Ozellikler, decimal GecelikFiyat, decimal ToplamTutar, Oda Kaynak);
public record OdaYonetimSatiri(int OdaNo, string Tip, int Kat, int Kapasite, string Ozellikler, decimal GecelikFiyat, string Durum, string BugunDurum, Oda Kaynak);
public record RezervasyonSatiri(int OdaNo, string Tip, string Misafir, DateTime Giris, DateTime Cikis, int Gece, decimal Konaklama, decimal Ekstra, decimal Tutar, string Durum, Rezervasyon Kaynak);
public record MisafirSatiri(string AdSoyad, string Eposta, string Telefon, string TcKimlik, int KonaklamaSayisi, decimal ToplamHarcama, string Notlar, Misafir Kaynak);
public record EkstraSatiri(string Aciklama, decimal Tutar, DateTime Tarih, EkstraHarcama Kaynak);

public class AnaForm : XtraForm
{
    private readonly RezervasyonServisi _servis;

    // Oda arama kontrolleri
    private readonly DateEdit _giris = TarihKutusuOlustur();
    private readonly DateEdit _cikis = TarihKutusuOlustur();
    private readonly SpinEdit _kisi = new() { Width = 62 };
    private readonly ComboBoxEdit _tipFiltre = AcilirListeOlustur(108, "Tümü", "Standart", "Deluxe", "Aile", "Suit");
    private readonly CheckEdit _tamKapasite = new() { Text = "Tam kapasite", Width = 112 };
    private readonly ComboBoxEdit _kayitliMisafir = AcilirListeOlustur(175, "+ Yeni Misafir");
    private readonly TextEdit _adSoyad = MetinKutusuOlustur(150, "Ad ve soyad");
    private readonly TextEdit _eposta = MetinKutusuOlustur(170, "ornek@eposta.com");
    private readonly TextEdit _telefon = MetinKutusuOlustur(125, "05xx xxx xx xx");
    private readonly ComboBoxEdit _odeme = AcilirListeOlustur(86, "Nakit", "Kart");
    private readonly TextEdit _cumle = MetinKutusuOlustur(400, "Örn: yarından itibaren 3 gece, 2 kişilik oda, 2000 TL altı");

    private List<Misafir> _kayitliMisafirListesi = new();

    // Oda yönetimi kontrolleri
    private readonly ComboBoxEdit _odaDurumFiltre = AcilirListeOlustur(125, "Tümü", "Müsait", "Temizlikte", "Bakımda");
    private readonly SpinEdit _yeniOdaNo = SayiKutusuOlustur(76, 100, 999, 104);
    private readonly ComboBoxEdit _yeniOdaTip = AcilirListeOlustur(108, "Standart", "Deluxe", "Aile", "Suit");
    private readonly SpinEdit _yeniOdaKat = SayiKutusuOlustur(58, 1, 30, 1);
    private readonly SpinEdit _yeniOdaFiyat = SayiKutusuOlustur(96, 250, 100000, 1800);
    private readonly TextEdit _yeniOdaOzellik = MetinKutusuOlustur(210, "Balkon, Wi-Fi, Klima...");

    private readonly SpinEdit _duzenleKat = SayiKutusuOlustur(58, 1, 30, 1);
    private readonly SpinEdit _duzenleFiyat = SayiKutusuOlustur(96, 250, 100000, 1500);
    private readonly TextEdit _duzenleOzellik = MetinKutusuOlustur(220, "Oda özellikleri");
    private readonly LabelControl _duzenleOdaBaslik = Tema.Rozet("Seçili oda yok", Tema.MaviArka, Tema.MaviAcik);

    // Rezervasyon & Ekstra harcama kontrolleri
    private readonly ComboBoxEdit _rezDurumFiltre = AcilirListeOlustur(130, "Tümü", "Onaylı", "Giriş Yapıldı", "Çıkış Yapıldı", "İptal");
    private readonly TextEdit _ekstraAciklama = MetinKutusuOlustur(200, "Harcama açıklaması");
    private readonly SpinEdit _ekstraTutar = SayiKutusuOlustur(95, 10, 50000, 350);
    private readonly LabelControl _seciliRezEkstraOzet = Tema.Rozet("Rezervasyon seçin", Tema.MorArka, Tema.Mor);

    // Misafir yönetimi kontrolleri
    private readonly TextEdit _misafirArama = MetinKutusuOlustur(260, "Ad, e-posta, telefon veya TC ile ara...");
    private readonly TextEdit _mAdSoyad = MetinKutusuOlustur(160, "Ad Soyad");
    private readonly TextEdit _mEposta = MetinKutusuOlustur(175, "E-posta");
    private readonly TextEdit _mTelefon = MetinKutusuOlustur(130, "Telefon");
    private readonly TextEdit _mTc = MetinKutusuOlustur(125, "TC Kimlik");
    private readonly TextEdit _mNotlar = MetinKutusuOlustur(210, "Özel notlar (VIP, alerji...)");
    private readonly LabelControl _misafirSayacRozet = Tema.Rozet("0 Misafir", Tema.TurkuazArka, Tema.TurkuazAcik);
    private readonly LabelControl _seciliMisafirBaslik = Tema.Rozet("Seçili misafir yok", Tema.MaviArka, Tema.MaviAcik);

    // Tablolar
    private readonly GridControl _odaTablosu;
    private readonly GridView _odaView;
    private readonly GridControl _asistanOdaTablosu;
    private readonly GridView _asistanOdaView;
    private readonly GridControl _odaYonetimTablosu;
    private readonly GridView _odaYonetimView;
    private readonly GridControl _rezTablosu;
    private readonly GridView _rezView;
    private readonly GridControl _yaklasanTablosu;
    private readonly GridView _yaklasanView;
    private readonly GridControl _misafirTablosu;
    private readonly GridView _misafirView;
    private readonly GridControl _misafirGecmisTablosu;
    private readonly GridView _misafirGecmisView;
    private readonly GridControl _ekstraTablosu;
    private readonly GridView _ekstraView;

    // Dashboard KPI & Grafikler
    private LabelControl _kpiDolulukDeger = null!;
    private LabelControl _kpiDolulukAlt = null!;
    private LabelControl _kpiMusaitDeger = null!;
    private LabelControl _kpiMusaitAlt = null!;
    private LabelControl _kpiRezDeger = null!;
    private LabelControl _kpiRezAlt = null!;
    private LabelControl _kpiGelirDeger = null!;
    private LabelControl _kpiGelirAlt = null!;
    private readonly ChartControl _durumGrafigi = Tema.KaranlikGrafikOlustur();
    private readonly ChartControl _tipGrafigi = Tema.KaranlikGrafikOlustur();

    // Navigasyon
    private readonly NavigationFrame _sayfalar = new() { Dock = DockStyle.Fill };
    private readonly NavigationPage _panelSayfasi = new();
    private readonly NavigationPage _aramaSayfasi = new();
    private readonly NavigationPage _odaYonetimSayfasi = new();
    private readonly NavigationPage _asistanSayfasi = new();
    private readonly NavigationPage _rezSayfasi = new();
    private readonly NavigationPage _misafirSayfasi = new();

    private readonly SimpleButton _navPanel;
    private readonly SimpleButton _navOdaAra;
    private readonly SimpleButton _navOdaYonetimi;
    private readonly SimpleButton _navAsistan;
    private readonly SimpleButton _navRezervasyonlar;
    private readonly SimpleButton _navMisafirler;

    // Canlı rozetler
    private readonly LabelControl _ustMusaitRozet = Tema.Rozet("0 Müsait", Tema.TurkuazArka, Tema.TurkuazAcik);
    private readonly LabelControl _ustDolulukRozet = Tema.Rozet("%0 Doluluk", Tema.KehribarArka, Tema.KehribarAcik);
    private readonly LabelControl _geceRozeti = Tema.Rozet("2 Gece", Tema.TurkuazArka, Tema.TurkuazAcik);
    private readonly LabelControl _odaSayacRozeti = Tema.Rozet("0 oda", Tema.TurkuazArka, Tema.TurkuazAcik);
    private readonly LabelControl _seciliOdaRozeti = Tema.Rozet("Listeden bir oda seçin", Tema.ZumrutArka, Tema.ZumrutAcik);
    private readonly LabelControl _odaYonetimRozet = Tema.Rozet("0 Oda", Tema.MaviArka, Tema.MaviAcik);
    private readonly LabelControl _rezOzetRozeti = Tema.Rozet("0 Aktif • 0 İptal", Tema.MaviArka, Tema.MaviAcik);
    private readonly LabelControl _asistanOlcutEtiketi = new()
    {
        Text = "Henüz sorgu yapılmadı — yukarıya aradığınız odayı yazıp 'Asistana Sor' düğmesine basın.",
        Dock = DockStyle.Fill,
        AutoSizeMode = LabelAutoSizeMode.None
    };

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(60) };
    private DateOnly _arananGiris;
    private DateOnly _arananCikis;

    public int AktifSayfaIndeksi { get; private set; }
    public bool TemaDegisimIstegi { get; private set; }

    public AnaForm(RezervasyonServisi servis, int baslangicSayfasi = 0)
    {
        _servis = servis;
        Text = "Otel Rezervasyon Otomasyonu";
        ClientSize = new Size(1340, 800);
        MinimumSize = new Size(1180, 720);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.TuvalArkaPlan;

        (_odaTablosu, _odaView) = OdaAramaTablosuOlustur();
        _odaView.FocusedRowChanged += (_, _) => SeciliOdaRozetiniGuncelle();

        (_asistanOdaTablosu, _asistanOdaView) = OdaAramaTablosuOlustur();
        _asistanOdaView.DoubleClick += (_, _) => AsistanOdasiniSecVeGec();

        (_odaYonetimTablosu, _odaYonetimView) = OdaYonetimTablosuOlustur();
        _odaYonetimView.FocusedRowChanged += (_, _) => SeciliOdaDuzenlemeyiDoldur();

        (_rezTablosu, _rezView) = RezervasyonTablosuOlustur();
        _rezView.FocusedRowChanged += (_, _) => SeciliRezEkstraOzetiniGuncelle();

        (_yaklasanTablosu, _yaklasanView) = RezervasyonTablosuOlustur();
        (_misafirTablosu, _misafirView) = MisafirTablosuOlustur();
        _misafirView.FocusedRowChanged += (_, _) => SeciliMisafiriYukle();
        (_misafirGecmisTablosu, _misafirGecmisView) = RezervasyonTablosuOlustur();
        (_ekstraTablosu, _ekstraView) = EkstraTablosuOlustur();

        _giris.DateTime = DateTime.Today.AddDays(1);
        _cikis.DateTime = DateTime.Today.AddDays(3);
        _giris.EditValueChanged += (_, _) => GeceRozetiniGuncelle();
        _cikis.EditValueChanged += (_, _) => GeceRozetiniGuncelle();
        _tipFiltre.SelectedIndexChanged += (_, _) => { if (IsHandleCreated) OdaAraGuvenli(); };
        _tamKapasite.CheckedChanged += (_, _) => { if (IsHandleCreated) OdaAraGuvenli(); };
        _tamKapasite.Properties.Appearance.ForeColor = Tema.AcikYazi;
        _tamKapasite.Properties.Appearance.Options.UseForeColor = true;
        _odaDurumFiltre.SelectedIndexChanged += (_, _) => { if (IsHandleCreated) OdaYonetiminiYenile(); };
        _rezDurumFiltre.SelectedIndexChanged += (_, _) => { if (IsHandleCreated) RezervasyonlariYenile(); };
        _misafirArama.EditValueChanged += (_, _) => { if (IsHandleCreated) MisafirleriYenile(); };
        _kayitliMisafir.SelectedIndexChanged += (_, _) => KayitliMisafirSecildi();

        _kisi.Properties.MinValue = 1;
        _kisi.Properties.MaxValue = 5;
        _kisi.Properties.IsFloatValue = false;
        _kisi.Properties.AllowNullInput = DefaultBoolean.False;
        _kisi.Value = 2;

        _navPanel = MenuDugmesi("Özet Panel", Tema.PanelIkonu, () => SayfaSec(0));
        _navOdaAra = MenuDugmesi("Oda Ara & Rezerve Et", Tema.OdaAraIkonu, () => SayfaSec(1));
        _navOdaYonetimi = MenuDugmesi("Oda Yönetimi", Tema.OdaYonetimIkonu, () => SayfaSec(2));
        _navAsistan = MenuDugmesi("Yapay Zeka Asistanı", Tema.YildizIkonu, () => SayfaSec(3));
        _navRezervasyonlar = MenuDugmesi("Rezervasyonlar", Tema.TakvimIkonu, () => SayfaSec(4));
        _navMisafirler = MenuDugmesi("Misafirler", Tema.MisafirIkonu, () => SayfaSec(5));

        var ustBaslik = BaslikPaneliOlustur();
        var yanMenu = YanMenuOlustur();

        _sayfalar.AllowTransitionAnimation = DefaultBoolean.True;
        _sayfalar.TransitionType = Transitions.Fade;
        foreach (var sayfa in new[] { _panelSayfasi, _aramaSayfasi, _odaYonetimSayfasi, _asistanSayfasi, _rezSayfasi, _misafirSayfasi })
            sayfa.BackColor = Tema.TuvalArkaPlan;

        _panelSayfasi.Controls.Add(DashboardIcerigiOlustur());
        _aramaSayfasi.Controls.Add(OdaAraIcerigiOlustur());
        _odaYonetimSayfasi.Controls.Add(OdaYonetimiIcerigiOlustur());
        _asistanSayfasi.Controls.Add(AsistanIcerigiOlustur());
        _rezSayfasi.Controls.Add(RezervasyonlarIcerigiOlustur());
        _misafirSayfasi.Controls.Add(MisafirlerIcerigiOlustur());
        _sayfalar.Pages.AddRange(new[] { _panelSayfasi, _aramaSayfasi, _odaYonetimSayfasi, _asistanSayfasi, _rezSayfasi, _misafirSayfasi });

        var anaAlan = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Tema.TuvalArkaPlan,
            Padding = new Padding(16)
        };
        anaAlan.Controls.Add(_sayfalar);

        Controls.AddRange(new Control[] { anaAlan, yanMenu, ustBaslik });
        SayfaSec(baslangicSayfasi);

        Load += (_, _) =>
        {
            GeceRozetiniGuncelle();
            TumEkranlariYenile();
        };
    }

    private Panel BaslikPaneliOlustur()
    {
        var baslik = new GradientPanel
        {
            Dock = DockStyle.Top,
            Height = 74,
            Padding = new Padding(20, 10, 20, 12)
        };
        baslik.Paint += (_, e) =>
        {
            var ikonAlani = new Rectangle(20, 17, 38, 38);
            using var ikonKutu = Tema.YuvarlakYol(ikonAlani, 10);
            using var ikonArka = new SolidBrush(Tema.TurkuazArka);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillPath(ikonArka, ikonKutu);
            using var kenar = new Pen(Tema.Turkuaz, 1.2f);
            e.Graphics.DrawPath(kenar, ikonKutu);
            using var bmp = Tema.OtelIkonu.Render(new Size(22, 22), null);
            e.Graphics.DrawImage(bmp, 28, 25);
        };

        var baslikMetni = new LabelControl
        {
            Text = "Otel Rezervasyon Otomasyonu",
            Location = new Point(70, 14),
            BackColor = Color.Transparent,
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        baslikMetni.Appearance.Font = new Font("Segoe UI", 14f, FontStyle.Bold);
        baslikMetni.Appearance.ForeColor = Color.White;
        baslikMetni.Appearance.Options.UseFont = true;
        baslikMetni.Appearance.Options.UseForeColor = true;

        var altMetin = new LabelControl
        {
            Text = $"Dashboard, oda yönetimi, check-in/out, ekstra harcamalar, misafir rehberi & AI  •  {DateTime.Today:dd MMMM yyyy}",
            Location = new Point(71, 41),
            BackColor = Color.Transparent,
            AutoSizeMode = LabelAutoSizeMode.Horizontal
        };
        altMetin.Appearance.Font = new Font("Segoe UI", 8.5f);
        altMetin.Appearance.ForeColor = Color.FromArgb(224, 242, 254);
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
        rozetKutusu.Controls.AddRange(new Control[] { _ustMusaitRozet, _ustDolulukRozet });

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
            using var cizgi = new SolidBrush(Tema.KartKenarlik);
            e.Graphics.FillRectangle(cizgi, 0, Height - 1, Width, 1);
        }
    }

    private Panel YanMenuOlustur()
    {
        var menu = new Panel
        {
            Dock = DockStyle.Left,
            Width = 236,
            BackColor = Tema.YanMenuArkaPlan,
            Padding = new Padding(14, 18, 14, 14)
        };
        menu.Paint += (_, e) =>
        {
            using var kalem = new Pen(Tema.KartKenarlik, 1f);
            e.Graphics.DrawLine(kalem, menu.Width - 1, 0, menu.Width - 1, menu.Height);
        };

        var bolum = new LabelControl
        {
            Text = "NAVİGASYON",
            Dock = DockStyle.Top,
            Height = 24
        };
        bolum.Appearance.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
        bolum.Appearance.ForeColor = Tema.SolukYazi;
        bolum.Appearance.Options.UseFont = true;
        bolum.Appearance.Options.UseForeColor = true;

        var bilgiKutu = Tema.KartOlustur(Tema.Kehribar, Tema.YanMenuVurgu, 3);
        bilgiKutu.Dock = DockStyle.Bottom;
        bilgiKutu.Height = 132;
        bilgiKutu.Padding = new Padding(12);

        var bilgiBaslik = new LabelControl { Text = "Oda Tipleri ve İndirimler", Dock = DockStyle.Top, Height = 22 };
        bilgiBaslik.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        bilgiBaslik.Appearance.ForeColor = Color.FromArgb(253, 230, 138);
        bilgiBaslik.Appearance.Options.UseFont = true;
        bilgiBaslik.Appearance.Options.UseForeColor = true;

        var bilgiDetay = new LabelControl
        {
            Text = "• Standart: 2 kişi\n• Deluxe: 3 kişi (4+ gece %5)\n• Suit: 4 kişi (5+ gece %10)\n• Aile: 5 kişi (5+ gece %8)",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        bilgiDetay.Appearance.Font = new Font("Segoe UI", 8.5f);
        bilgiDetay.Appearance.ForeColor = Tema.YanMenuYazi;
        bilgiDetay.Appearance.Options.UseFont = true;
        bilgiDetay.Appearance.Options.UseForeColor = true;
        bilgiKutu.Controls.AddRange(new Control[] { bilgiDetay, bilgiBaslik });

        var temaDugmesi = Tema.RenkliDugme(
            Tema.KoyuMod ? "Açık Tema" : "Koyu Tema",
            Tema.YanMenuVurgu,
            Tema.TurkuazKoyu,
            Tema.KoyuMod ? Tema.GunesIkonu : Tema.AyIkonu);
        temaDugmesi.Dock = DockStyle.Bottom;
        temaDugmesi.Height = 38;
        temaDugmesi.Click += (_, _) =>
        {
            Tema.TemaUygula(!Tema.KoyuMod);
            TemaDegisimIstegi = true;
            Close();
        };
        var temaBosluk = new Panel { Dock = DockStyle.Bottom, Height = 10, BackColor = Tema.YanMenuArkaPlan };

        menu.Controls.AddRange(new Control[]
        {
            _navMisafirler,
            MenuBosluk(),
            _navRezervasyonlar,
            MenuBosluk(),
            _navAsistan,
            MenuBosluk(),
            _navOdaYonetimi,
            MenuBosluk(),
            _navOdaAra,
            MenuBosluk(),
            _navPanel,
            bolum,
            temaDugmesi,
            temaBosluk,
            bilgiKutu
        });
        return menu;

        Panel MenuBosluk() => new() { Dock = DockStyle.Top, Height = 6, BackColor = Tema.YanMenuArkaPlan };
    }

    // ==================== 1. ÖZET PANEL (DASHBOARD) ====================
    private Control DashboardIcerigiOlustur()
    {
        var kok = new Panel { Dock = DockStyle.Fill, BackColor = Tema.TuvalArkaPlan };

        var kpiGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 108,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Tema.TuvalArkaPlan
        };
        for (var i = 0; i < 4; i++)
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var (k1, d1, a1) = Tema.KpiKartiOlustur("Bugünkü Doluluk", Tema.Turkuaz);
        var (k2, d2, a2) = Tema.KpiKartiOlustur("Müsait Odalar", Tema.Mavi);
        var (k3, d3, a3) = Tema.KpiKartiOlustur("Aktif Rezervasyon", Tema.YapayZeka);
        var (k4, d4, a4) = Tema.KpiKartiOlustur("Toplam Gelir", Tema.Zumrut);
        k4.Margin = Padding.Empty;
        (_kpiDolulukDeger, _kpiDolulukAlt) = (d1, a1);
        (_kpiMusaitDeger, _kpiMusaitAlt) = (d2, a2);
        (_kpiRezDeger, _kpiRezAlt) = (d3, a3);
        (_kpiGelirDeger, _kpiGelirAlt) = (d4, a4);

        kpiGrid.Controls.Add(k1, 0, 0);
        kpiGrid.Controls.Add(k2, 1, 0);
        kpiGrid.Controls.Add(k3, 2, 0);
        kpiGrid.Controls.Add(k4, 3, 0);

        var grafikGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 250,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Tema.TuvalArkaPlan
        };
        grafikGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44f));
        grafikGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56f));
        grafikGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var solGrafikKart = Tema.KartOlustur(Tema.Mavi);
        solGrafikKart.Dock = DockStyle.Fill;
        solGrafikKart.Margin = new Padding(0, 0, 12, 0);
        solGrafikKart.Padding = new Padding(14, 12, 14, 10);
        solGrafikKart.Controls.AddRange(new Control[]
        {
            _durumGrafigi,
            KartBasligi("Oda Durumu Dağılımı", Tema.MaviAcik)
        });

        var sagGrafikKart = Tema.KartOlustur(Tema.Kehribar);
        sagGrafikKart.Dock = DockStyle.Fill;
        sagGrafikKart.Padding = new Padding(14, 12, 14, 10);
        sagGrafikKart.Controls.AddRange(new Control[]
        {
            _tipGrafigi,
            KartBasligi("Oda Tipine Göre Toplam Gelir (TL)", Tema.KehribarAcik)
        });

        grafikGrid.Controls.Add(solGrafikKart, 0, 0);
        grafikGrid.Controls.Add(sagGrafikKart, 1, 0);

        var altKart = Tema.KartOlustur(Tema.Turkuaz, Tema.KartArkaPlan, 0);
        altKart.Dock = DockStyle.Fill;
        altKart.Padding = new Padding(16, 12, 16, 14);
        var altBaslik = KartBasligi("Yaklaşan ve Devam Eden Rezervasyonlar", Tema.TurkuazAcik);
        var tabloKapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0), BackColor = Color.Transparent };
        tabloKapsayici.Controls.Add(_yaklasanTablosu);
        altKart.Controls.AddRange(new Control[] { tabloKapsayici, altBaslik });

        kok.Controls.AddRange(new Control[]
        {
            altKart,
            Bosluk(DockStyle.Top, 12),
            grafikGrid,
            Bosluk(DockStyle.Top, 12),
            kpiGrid
        });
        return kok;
    }

    // ==================== 2. ODA ARA & REZERVE ET ====================
    private Control OdaAraIcerigiOlustur()
    {
        var kok = new Panel { Dock = DockStyle.Fill, BackColor = Tema.TuvalArkaPlan };

        var aramaKart = Tema.KartOlustur(Tema.Turkuaz);
        aramaKart.Dock = DockStyle.Top;
        aramaKart.Height = 96;
        aramaKart.Padding = new Padding(16, 14, 16, 12);

        var aramaBaslik = KartBasligi("Tarih, Kapasite ve Oda Tipi Filtresi", Tema.TurkuazAcik);
        var aramaDugmesi = Dugme("Oda Ara", Tema.TurkuazKoyu, Tema.Turkuaz, Tema.OdaAraIkonu, () => OdaAra(), 115);
        _tamKapasite.Margin = new Padding(0, 6, 10, 0);
        var aramaSatir = YataySatir(
            Etiket("Giriş"), _giris,
            Etiket("Çıkış"), _cikis,
            Etiket("Kişi"), _kisi,
            _tamKapasite,
            Etiket("Tip"), _tipFiltre,
            _geceRozeti,
            aramaDugmesi);
        aramaKart.Controls.AddRange(new Control[] { aramaSatir, aramaBaslik });

        var odaKart = Tema.KartOlustur(Tema.Turkuaz, Tema.KartArkaPlan, 0);
        odaKart.Dock = DockStyle.Fill;
        odaKart.Padding = new Padding(16, 12, 16, 14);

        var odaUst = new Panel { Dock = DockStyle.Top, Height = 34, BackColor = Color.Transparent };
        var odaBaslik = new LabelControl { Text = "Müsait Odalar", Dock = DockStyle.Left, AutoSizeMode = LabelAutoSizeMode.Horizontal };
        odaBaslik.Appearance.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
        odaBaslik.Appearance.ForeColor = Tema.AcikYazi;
        odaBaslik.Appearance.Options.UseFont = true;
        odaBaslik.Appearance.Options.UseForeColor = true;

        var rozetSatir = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            BackColor = Color.Transparent,
            WrapContents = false
        };
        var indirimRozeti = Tema.Rozet("Uzun konaklamada otomatik indirim", Tema.KehribarArka, Tema.KehribarAcik);
        _odaSayacRozeti.Margin = new Padding(0, 0, 8, 0);
        rozetSatir.Controls.AddRange(new Control[] { _odaSayacRozeti, indirimRozeti });
        odaUst.Controls.AddRange(new Control[] { rozetSatir, odaBaslik });

        var tabloKapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0), BackColor = Color.Transparent };
        tabloKapsayici.Controls.Add(_odaTablosu);
        odaKart.Controls.AddRange(new Control[] { tabloKapsayici, odaUst });

        var kayitKart = Tema.KartOlustur(Tema.Zumrut);
        kayitKart.Dock = DockStyle.Bottom;
        kayitKart.Height = 112;
        kayitKart.Padding = new Padding(16, 12, 16, 12);

        var kayitUst = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = Color.Transparent };
        var kayitSol = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            AutoSize = true,
            BackColor = Color.Transparent,
            WrapContents = false
        };
        var kayitBaslik = new LabelControl { Text = "Rezervasyon Bilgileri", Margin = new Padding(0, 5, 14, 0) };
        kayitBaslik.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        kayitBaslik.Appearance.ForeColor = Tema.ZumrutAcik;
        kayitBaslik.Appearance.Options.UseFont = true;
        kayitBaslik.Appearance.Options.UseForeColor = true;
        kayitSol.Controls.AddRange(new Control[] { kayitBaslik, Etiket("Kayıtlı Misafir"), _kayitliMisafir });
        _seciliOdaRozeti.Dock = DockStyle.Right;
        kayitUst.Controls.AddRange(new Control[] { _seciliOdaRozeti, kayitSol });

        var rezDugmesi = Dugme("Rezerve Et", Tema.ZumrutKoyu, Tema.Zumrut, Tema.OnayIkonu, RezerveEt, 130);
        rezDugmesi.Dock = DockStyle.Right;
        var kayitAlt = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 4, 0, 0) };
        var kayitSatir = YataySatir(
            Etiket("Ad Soyad"), _adSoyad,
            Etiket("E-posta"), _eposta,
            Etiket("Tel"), _telefon,
            Etiket("Ödeme"), _odeme);
        kayitAlt.Controls.AddRange(new Control[] { kayitSatir, rezDugmesi });
        kayitKart.Controls.AddRange(new Control[] { kayitAlt, kayitUst });

        kok.Controls.AddRange(new Control[]
        {
            odaKart,
            Bosluk(DockStyle.Top, 12),
            aramaKart,
            Bosluk(DockStyle.Bottom, 12),
            kayitKart
        });
        return kok;
    }

    // ==================== 3. ODA YÖNETİMİ ====================
    private Control OdaYonetimiIcerigiOlustur()
    {
        var kok = new Panel { Dock = DockStyle.Fill, BackColor = Tema.TuvalArkaPlan };

        var ustKart = Tema.KartOlustur(Tema.Mavi);
        ustKart.Dock = DockStyle.Top;
        ustKart.Height = 76;
        ustKart.Padding = new Padding(16, 14, 16, 12);

        var sol = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            AutoSize = true,
            BackColor = Color.Transparent,
            WrapContents = false,
            Padding = new Padding(0, 4, 0, 0)
        };
        sol.Controls.AddRange(new Control[] { Etiket("Durum Filtresi"), _odaDurumFiltre, _odaYonetimRozet });
        _odaDurumFiltre.Margin = new Padding(0, 0, 12, 0);

        var sag = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            BackColor = Color.Transparent,
            WrapContents = false,
            Padding = new Padding(0, 2, 0, 0)
        };
        var btnMusait = Dugme("Müsait Yap", Tema.ZumrutKoyu, Tema.Zumrut, Tema.OnayIkonu, () => SeciliOdaDurumuDegistir(OdaDurumu.Musait), 118);
        var btnTemizlik = Dugme("Temizlikte", Tema.KehribarKoyu, Tema.Kehribar, Tema.YildizIkonu, () => SeciliOdaDurumuDegistir(OdaDurumu.Temizlikte), 116);
        var btnBakim = Dugme("Bakımda", Tema.MaviKoyu, Tema.Mavi, Tema.OdaYonetimIkonu, () => SeciliOdaDurumuDegistir(OdaDurumu.Bakimda), 108);
        var btnOdaSil = Dugme("Odayı Sil", Tema.MercanKoyu, Tema.Mercan, Tema.IptalIkonu, SeciliOdayiSil, 108);
        btnMusait.Margin = new Padding(0, 0, 8, 0);
        btnTemizlik.Margin = new Padding(0, 0, 8, 0);
        btnBakim.Margin = new Padding(0, 0, 8, 0);
        sag.Controls.AddRange(new Control[] { btnMusait, btnTemizlik, btnBakim, btnOdaSil });
        ustKart.Controls.AddRange(new Control[] { sag, sol });

        var tabloKart = Tema.KartOlustur(Tema.Mavi, Tema.KartArkaPlan, 0);
        tabloKart.Dock = DockStyle.Fill;
        tabloKart.Padding = new Padding(16, 12, 16, 14);
        var tabloKapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0), BackColor = Color.Transparent };
        tabloKapsayici.Controls.Add(_odaYonetimTablosu);
        tabloKart.Controls.AddRange(new Control[] { tabloKapsayici, KartBasligi("Tüm Odalar ve Anlık Durumları", Tema.MaviAcik) });

        var altAlan = new Panel { Dock = DockStyle.Bottom, Height = 196, BackColor = Tema.TuvalArkaPlan };

        var duzenleKart = Tema.KartOlustur(Tema.Kehribar);
        duzenleKart.Dock = DockStyle.Top;
        duzenleKart.Height = 92;
        duzenleKart.Padding = new Padding(16, 12, 16, 10);

        var duzenleUst = new Panel { Dock = DockStyle.Top, Height = 26, BackColor = Color.Transparent };
        var duzenleBaslik = KartBasligi("Seçili Odayı Düzenle", Tema.KehribarAcik);
        duzenleBaslik.Dock = DockStyle.Left;
        _duzenleOdaBaslik.Dock = DockStyle.Right;
        duzenleUst.Controls.AddRange(new Control[] { _duzenleOdaBaslik, duzenleBaslik });

        var guncelleBtn = Dugme("Değişiklikleri Kaydet", Tema.KehribarKoyu, Tema.Kehribar, Tema.OnayIkonu, SeciliOdayiGuncelle, 185);
        var duzenleSatir = YataySatir(
            Etiket("Kat"), _duzenleKat,
            Etiket("Gecelik TL"), _duzenleFiyat,
            Etiket("Özellikler"), _duzenleOzellik,
            guncelleBtn);
        duzenleKart.Controls.AddRange(new Control[] { duzenleSatir, duzenleUst });

        var ekleKart = Tema.KartOlustur(Tema.Zumrut);
        ekleKart.Dock = DockStyle.Bottom;
        ekleKart.Height = 92;
        ekleKart.Padding = new Padding(16, 12, 16, 10);

        var ekleBaslik = KartBasligi("Yeni Oda Ekle", Tema.ZumrutAcik);
        var ekleBtn = Dugme("Oda Ekle", Tema.ZumrutKoyu, Tema.Zumrut, Tema.EkleIkonu, YeniOdaEkle, 118);
        var ekleSatir = YataySatir(
            Etiket("No"), _yeniOdaNo,
            Etiket("Tip"), _yeniOdaTip,
            Etiket("Kat"), _yeniOdaKat,
            Etiket("Fiyat"), _yeniOdaFiyat,
            Etiket("Özellikler"), _yeniOdaOzellik,
            ekleBtn);
        ekleKart.Controls.AddRange(new Control[] { ekleSatir, ekleBaslik });

        altAlan.Controls.AddRange(new Control[] { ekleKart, duzenleKart });

        kok.Controls.AddRange(new Control[]
        {
            tabloKart,
            Bosluk(DockStyle.Top, 12),
            ustKart,
            Bosluk(DockStyle.Bottom, 12),
            altAlan
        });
        return kok;
    }

    // ==================== 4. YAPAY ZEKA ASİSTANI ====================
    private Control AsistanIcerigiOlustur()
    {
        var kok = new Panel { Dock = DockStyle.Fill, BackColor = Tema.TuvalArkaPlan };

        var sorguKart = Tema.KartOlustur(Tema.YapayZeka, Tema.KartArkaPlan);
        sorguKart.Dock = DockStyle.Top;
        sorguKart.Height = 148;
        sorguKart.Padding = new Padding(16, 14, 16, 14);

        var baslik = KartBasligi("Yapay Zeka Oda Asistanı", Tema.YapayZekaAcik,
            "Doğal dille arayın — Gemini tarih, tam kişi kapasitesi, oda tipi ve bütçeyi otomatik filtreler");

        var sorDugmesi = Tema.RenkliDugme("Asistana Sor", Tema.YapayZekaButon, Tema.YapayZeka, Tema.YildizIkonu, 155);
        sorDugmesi.Dock = DockStyle.Right;
        sorDugmesi.Click += async (_, _) => await AsistanaSor(sorDugmesi);
        _cumle.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            sorDugmesi.PerformClick();
        };

        var girisSatiri = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.Transparent, Padding = new Padding(0, 6, 0, 0) };
        var dugmeBosluk = new Panel { Dock = DockStyle.Right, Width = 10, BackColor = Color.Transparent };
        _cumle.Dock = DockStyle.Fill;
        girisSatiri.Controls.AddRange(new Control[] { _cumle, dugmeBosluk, sorDugmesi });

        var ornekSatir = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            WrapContents = false,
            Padding = new Padding(0, 10, 0, 0)
        };
        var ornekEtiket = Etiket("Örnekler:");
        ornekEtiket.Margin = new Padding(0, 6, 8, 0);
        ornekSatir.Controls.Add(ornekEtiket);
        foreach (var ornek in new[]
                 {
                     "Yarından itibaren 3 gece, 2 kişilik oda",
                     "Bu hafta sonu 3 kişilik deluxe oda",
                     "5 gece 4 kişilik suit oda"
                 })
            ornekSatir.Controls.Add(OrnekCipOlustur(ornek, sorDugmesi));

        sorguKart.Controls.AddRange(new Control[] { ornekSatir, girisSatiri, baslik });

        var ozetKart = Tema.KartOlustur(Tema.Turkuaz);
        ozetKart.Dock = DockStyle.Top;
        ozetKart.Height = 72;
        ozetKart.Padding = new Padding(16, 12, 16, 12);

        _asistanOlcutEtiketi.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        _asistanOlcutEtiketi.Appearance.ForeColor = Tema.AcikYazi;
        _asistanOlcutEtiketi.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        _asistanOlcutEtiketi.Appearance.Options.UseFont = true;
        _asistanOlcutEtiketi.Appearance.Options.UseForeColor = true;
        _asistanOlcutEtiketi.Appearance.Options.UseTextOptions = true;

        var gecDugmesi = Tema.RenkliDugme("Seçili Oda ile Rezervasyona Geç", Tema.ZumrutKoyu, Tema.Zumrut, Tema.OnayIkonu, 250);
        gecDugmesi.Dock = DockStyle.Right;
        gecDugmesi.Click += (_, _) => AsistanOdasiniSecVeGec();

        var ozetBosluk = new Panel { Dock = DockStyle.Right, Width = 12, BackColor = Color.Transparent };
        ozetKart.Controls.AddRange(new Control[] { _asistanOlcutEtiketi, ozetBosluk, gecDugmesi });

        var sonucKart = Tema.KartOlustur(Tema.Turkuaz, Tema.KartArkaPlan, 0);
        sonucKart.Dock = DockStyle.Fill;
        sonucKart.Padding = new Padding(16, 12, 16, 14);
        var sonucBaslik = KartBasligi("Asistanın Bulduğu Uygun Odalar (rezervasyona geçmek için çift tıklayın)", Tema.TurkuazAcik);
        var tabloKapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0), BackColor = Color.Transparent };
        tabloKapsayici.Controls.Add(_asistanOdaTablosu);
        sonucKart.Controls.AddRange(new Control[] { tabloKapsayici, sonucBaslik });

        kok.Controls.AddRange(new Control[]
        {
            sonucKart,
            Bosluk(DockStyle.Top, 12),
            ozetKart,
            Bosluk(DockStyle.Top, 12),
            sorguKart
        });
        return kok;
    }

    // ==================== 5. REZERVASYONLAR & CHECK-IN/OUT & EKSTRALAR ====================
    private Control RezervasyonlarIcerigiOlustur()
    {
        var kok = new Panel { Dock = DockStyle.Fill, BackColor = Tema.TuvalArkaPlan };

        var ustKart = Tema.KartOlustur(Tema.Turkuaz);
        ustKart.Dock = DockStyle.Top;
        ustKart.Height = 76;
        ustKart.Padding = new Padding(16, 14, 16, 12);

        var sol = new FlowLayoutPanel
        {
            Dock = DockStyle.Left,
            AutoSize = true,
            BackColor = Color.Transparent,
            WrapContents = false,
            Padding = new Padding(0, 4, 0, 0)
        };
        _rezDurumFiltre.Margin = new Padding(0, 0, 10, 0);
        sol.Controls.AddRange(new Control[] { Etiket("Durum"), _rezDurumFiltre, _rezOzetRozeti });

        var sag = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            BackColor = Color.Transparent,
            WrapContents = false,
            Padding = new Padding(0, 2, 0, 0)
        };
        var btnCheckIn = Dugme("Check-in Yap", Tema.ZumrutKoyu, Tema.Zumrut, Tema.OnayIkonu, CheckInYap, 132);
        var btnCheckOut = Dugme("Check-out Yap", Tema.MaviKoyu, Tema.Mavi, Tema.TakvimIkonu, CheckOutYap, 138);
        var btnFatura = Dugme("Fatura Özeti", Tema.YapayZekaButon, Tema.YapayZeka, Tema.FaturaIkonu, FaturaOzetiGoster, 130);
        var btnIptal = Dugme("İptal Et", Tema.MercanKoyu, Tema.Mercan, Tema.IptalIkonu, IptalEt, 102);
        btnCheckIn.Margin = new Padding(0, 0, 8, 0);
        btnCheckOut.Margin = new Padding(0, 0, 8, 0);
        btnFatura.Margin = new Padding(0, 0, 8, 0);
        sag.Controls.AddRange(new Control[] { btnCheckIn, btnCheckOut, btnFatura, btnIptal });
        ustKart.Controls.AddRange(new Control[] { sag, sol });

        var tabloKart = Tema.KartOlustur(Tema.Mavi, Tema.KartArkaPlan, 0);
        tabloKart.Dock = DockStyle.Fill;
        tabloKart.Padding = new Padding(16);
        tabloKart.Controls.Add(_rezTablosu);

        // Alt Ekstra Harcamalar Alanı (Sol: Ekleme, Sağ: Seçili Rezervasyon Ekstra Listesi & Silme)
        var ekstraAltGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 164,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Tema.TuvalArkaPlan
        };
        ekstraAltGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
        ekstraAltGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
        ekstraAltGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var ekstraKart = Tema.KartOlustur(Tema.Mor);
        ekstraKart.Dock = DockStyle.Fill;
        ekstraKart.Margin = new Padding(0, 0, 12, 0);
        ekstraKart.Padding = new Padding(14, 12, 14, 10);

        var ekstraUst = new Panel { Dock = DockStyle.Top, Height = 26, BackColor = Color.Transparent };
        var ekstraBaslik = KartBasligi("Ekstra Harcama Ekle", Tema.Mor);
        ekstraBaslik.Dock = DockStyle.Left;
        _seciliRezEkstraOzet.Dock = DockStyle.Right;
        ekstraUst.Controls.AddRange(new Control[] { _seciliRezEkstraOzet, ekstraBaslik });

        var hizliSatir = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 40,
            BackColor = Color.Transparent,
            WrapContents = false,
            Padding = new Padding(0, 6, 0, 0)
        };
        foreach (var (ad, fiyat) in new[]
                 {
                     ("Kahvaltı", 350m),
                     ("Oda Servisi", 500m),
                     ("Spa", 900m),
                     ("Minibar", 250m),
                     ("Transfer", 750m)
                 })
        {
            var hBtn = Tema.RenkliDugme($"{ad} ({fiyat:N0})", Tema.MaviKoyu, Tema.Mavi);
            hBtn.Height = 28;
            hBtn.Margin = new Padding(0, 0, 6, 0);
            hBtn.Click += (_, _) => EkstraHarcamaUygula(ad, fiyat);
            hizliSatir.Controls.Add(hBtn);
        }

        var ozelBtn = Dugme("Ekle", Tema.YapayZekaButon, Tema.YapayZeka, Tema.EkleIkonu,
            () => EkstraHarcamaUygula(_ekstraAciklama.Text, _ekstraTutar.Value), 96);
        var ekstraSatir = YataySatir(
            Etiket("Açıklama"), _ekstraAciklama,
            Etiket("TL"), _ekstraTutar,
            ozelBtn);

        ekstraKart.Controls.AddRange(new Control[] { ekstraSatir, hizliSatir, ekstraUst });

        var ekstraListeKart = Tema.KartOlustur(Tema.Kehribar);
        ekstraListeKart.Dock = DockStyle.Fill;
        ekstraListeKart.Padding = new Padding(14, 10, 14, 10);

        var ekstraListeUst = new Panel { Dock = DockStyle.Top, Height = 30, BackColor = Color.Transparent };
        var ekstraListeBaslik = KartBasligi("Seçili Rezervasyon Ekstraları", Tema.KehribarAcik);
        ekstraListeBaslik.Dock = DockStyle.Left;
        var ekstraSilBtn = Dugme("Ekstrayı Sil", Tema.MercanKoyu, Tema.Mercan, Tema.IptalIkonu, SeciliEkstrayiSil, 118);
        ekstraSilBtn.Height = 28;
        ekstraSilBtn.Dock = DockStyle.Right;
        ekstraListeUst.Controls.AddRange(new Control[] { ekstraSilBtn, ekstraListeBaslik });
        var ekstraTabloKapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0), BackColor = Color.Transparent };
        ekstraTabloKapsayici.Controls.Add(_ekstraTablosu);
        ekstraListeKart.Controls.AddRange(new Control[] { ekstraTabloKapsayici, ekstraListeUst });

        ekstraAltGrid.Controls.Add(ekstraKart, 0, 0);
        ekstraAltGrid.Controls.Add(ekstraListeKart, 1, 0);

        kok.Controls.AddRange(new Control[]
        {
            tabloKart,
            Bosluk(DockStyle.Top, 12),
            ustKart,
            Bosluk(DockStyle.Bottom, 12),
            ekstraAltGrid
        });
        return kok;
    }

    // ==================== 6. MİSAFİR YÖNETİMİ ====================
    private Control MisafirlerIcerigiOlustur()
    {
        var kok = new Panel { Dock = DockStyle.Fill, BackColor = Tema.TuvalArkaPlan };

        var ustKart = Tema.KartOlustur(Tema.Turkuaz);
        ustKart.Dock = DockStyle.Top;
        ustKart.Height = 72;
        ustKart.Padding = new Padding(16, 14, 16, 12);

        var aramaSatir = YataySatir(Etiket("Misafir Ara"), _misafirArama, _misafirSayacRozet);
        ustKart.Controls.Add(aramaSatir);

        // Orta: Kayıtlı Misafirler Tablosu
        var listeKart = Tema.KartOlustur(Tema.Turkuaz, Tema.KartArkaPlan, 0);
        listeKart.Dock = DockStyle.Fill;
        listeKart.Padding = new Padding(16, 12, 16, 14);
        var listeKapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0), BackColor = Color.Transparent };
        listeKapsayici.Controls.Add(_misafirTablosu);
        listeKart.Controls.AddRange(new Control[] { listeKapsayici, KartBasligi("Kayıtlı Misafir Rehberi", Tema.TurkuazAcik) });

        // Alt: Sol = Seçili Misafirin Konaklama Geçmişi, Sağ = Misafir Ekle / Düzenle
        var altGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 250,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Tema.TuvalArkaPlan
        };
        altGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56f));
        altGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44f));
        altGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var gecmisKart = Tema.KartOlustur(Tema.Mavi);
        gecmisKart.Dock = DockStyle.Fill;
        gecmisKart.Margin = new Padding(0, 0, 12, 0);
        gecmisKart.Padding = new Padding(14, 12, 14, 12);

        var gecmisUst = new Panel { Dock = DockStyle.Top, Height = 26, BackColor = Color.Transparent };
        var gecmisBaslik = KartBasligi("Konaklama Geçmişi", Tema.MaviAcik);
        gecmisBaslik.Dock = DockStyle.Left;
        _seciliMisafirBaslik.Dock = DockStyle.Right;
        gecmisUst.Controls.AddRange(new Control[] { _seciliMisafirBaslik, gecmisBaslik });
        var gecmisKapsayici = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0), BackColor = Color.Transparent };
        gecmisKapsayici.Controls.Add(_misafirGecmisTablosu);
        gecmisKart.Controls.AddRange(new Control[] { gecmisKapsayici, gecmisUst });

        var formKart = Tema.KartOlustur(Tema.Zumrut);
        formKart.Dock = DockStyle.Fill;
        formKart.Padding = new Padding(14, 12, 14, 12);

        var formBaslik = KartBasligi("Misafir Bilgileri (Ekle / Güncelle / Sil)", Tema.ZumrutAcik);
        var formGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 132,
            ColumnCount = 4,
            RowCount = 3,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 6, 0, 0)
        };
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        for (var i = 0; i < 3; i++)
            formGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 40f));

        foreach (var kutu in new[] { _mAdSoyad, _mEposta, _mTelefon, _mTc, _mNotlar })
        {
            kutu.Dock = DockStyle.Fill;
            kutu.Margin = new Padding(0, 4, 8, 4);
        }
        formGrid.Controls.Add(Etiket("Ad Soyad"), 0, 0);
        formGrid.Controls.Add(_mAdSoyad, 1, 0);
        formGrid.Controls.Add(Etiket("E-posta"), 2, 0);
        formGrid.Controls.Add(_mEposta, 3, 0);
        formGrid.Controls.Add(Etiket("Telefon"), 0, 1);
        formGrid.Controls.Add(_mTelefon, 1, 1);
        formGrid.Controls.Add(Etiket("TC Kimlik"), 2, 1);
        formGrid.Controls.Add(_mTc, 3, 1);
        formGrid.Controls.Add(Etiket("Notlar"), 0, 2);
        formGrid.Controls.Add(_mNotlar, 1, 2);
        formGrid.SetColumnSpan(_mNotlar, 3);

        var btnYeniMisafir = Dugme("Yeni Ekle", Tema.ZumrutKoyu, Tema.Zumrut, Tema.EkleIkonu, YeniMisafirEkle, 118);
        var btnMisafirGuncelle = Dugme("Güncelle", Tema.KehribarKoyu, Tema.Kehribar, Tema.OnayIkonu, SeciliMisafiriGuncelle, 114);
        var btnMisafirSil = Dugme("Misafiri Sil", Tema.MercanKoyu, Tema.Mercan, Tema.IptalIkonu, SeciliMisafiriSil, 122);
        var butonSatiri = YataySatir(btnYeniMisafir, btnMisafirGuncelle, btnMisafirSil);
        butonSatiri.Dock = DockStyle.Fill;

        formKart.Controls.AddRange(new Control[] { butonSatiri, formGrid, formBaslik });

        altGrid.Controls.Add(gecmisKart, 0, 0);
        altGrid.Controls.Add(formKart, 1, 0);

        kok.Controls.AddRange(new Control[]
        {
            listeKart,
            Bosluk(DockStyle.Top, 12),
            ustKart,
            Bosluk(DockStyle.Bottom, 12),
            altGrid
        });
        return kok;
    }

    // ==================== İŞ AKIŞI VE VERİ YENİLEME ====================
    private void SayfaSec(int indeks)
    {
        AktifSayfaIndeksi = indeks;
        _sayfalar.SelectedPage = indeks switch
        {
            0 => _panelSayfasi,
            1 => _aramaSayfasi,
            2 => _odaYonetimSayfasi,
            3 => _asistanSayfasi,
            4 => _rezSayfasi,
            _ => _misafirSayfasi
        };
        NavigasyonStili(_navPanel, indeks == 0);
        NavigasyonStili(_navOdaAra, indeks == 1);
        NavigasyonStili(_navOdaYonetimi, indeks == 2);
        NavigasyonStili(_navAsistan, indeks == 3);
        NavigasyonStili(_navRezervasyonlar, indeks == 4);
        NavigasyonStili(_navMisafirler, indeks == 5);
    }

    private static void NavigasyonStili(SimpleButton dugme, bool secili)
    {
        dugme.Appearance.BackColor = secili ? Tema.TurkuazKoyu : Tema.YanMenuArkaPlan;
        dugme.Appearance.ForeColor = secili ? Color.White : Tema.YanMenuYazi;
        dugme.Appearance.Font = new Font("Segoe UI", 9.5f, secili ? FontStyle.Bold : FontStyle.Regular);
        dugme.AppearanceHovered.BackColor = secili ? Tema.TurkuazKoyu : Tema.YanMenuVurgu;
        dugme.AppearanceHovered.ForeColor = Color.White;
    }

    private void TumEkranlariYenile()
    {
        OdaAraGuvenli();
        OdaYonetiminiYenile();
        RezervasyonlariYenile();
        MisafirleriYenile();
        KayitliMisafirListesiniYenile();
        DashboardYenile();
    }

    private void DashboardYenile()
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var ozet = _servis.OzetGetir(bugun);

        _kpiDolulukDeger.Text = $"%{ozet.DolulukOrani:0.#}";
        _kpiDolulukAlt.Text = $"{ozet.BugunDoluOda} / {ozet.ToplamOda} oda bugün dolu";

        _kpiMusaitDeger.Text = $"{ozet.MusaitOda} / {ozet.ToplamOda}";
        _kpiMusaitAlt.Text = $"{ozet.TemizlikteOda} temizlikte  •  {ozet.BakimdaOda} bakımda";

        _kpiRezDeger.Text = ozet.AktifRezervasyon.ToString();
        _kpiRezAlt.Text = $"Bugün {ozet.BugunGirisSayisi} giriş  •  {ozet.BugunCikisSayisi} çıkış";

        _kpiGelirDeger.Text = $"{ozet.ToplamGelir:N0} TL";
        _kpiGelirAlt.Text = $"{_servis.Misafirler.Count} kayıtlı misafir  •  {ozet.IptalRezervasyon} iptal";

        _ustMusaitRozet.Text = $"  {ozet.MusaitOda} Müsait Oda  ";
        _ustDolulukRozet.Text = $"  %{ozet.DolulukOrani:0.#} Doluluk  ";

        // 1. Oda Durumu Halka Grafiği (Doughnut)
        _durumGrafigi.Series.Clear();
        var durumSerisi = new Series("Oda Durumu", ViewType.Doughnut);
        var noktalar = new (string Ad, int Deger, Color Renk)[]
        {
            ("Müsait", ozet.MusaitOda, Tema.Zumrut),
            ("Bugün Dolu", ozet.BugunDoluOda, Tema.Mavi),
            ("Temizlikte", ozet.TemizlikteOda, Tema.Kehribar),
            ("Bakımda", ozet.BakimdaOda, Tema.Mercan)
        };
        foreach (var (ad, deger, renk) in noktalar)
        {
            if (deger <= 0) continue;
            durumSerisi.Points.Add(new SeriesPoint(ad, deger) { Color = renk });
        }
        if (durumSerisi.Points.Count == 0)
            durumSerisi.Points.Add(new SeriesPoint("Kayıt yok", 1) { Color = Tema.KartKenarlik });

        if (durumSerisi.View is DoughnutSeriesView dView)
        {
            dView.HoleRadiusPercent = 58;
            dView.Border.Visibility = DefaultBoolean.False;
        }
        durumSerisi.LegendTextPattern = "{A}: {V}";
        durumSerisi.LabelsVisibility = DefaultBoolean.True;
        durumSerisi.Label.TextPattern = "{V}";
        durumSerisi.Label.TextColor = Tema.AcikYazi;
        durumSerisi.Label.BackColor = Color.Transparent;
        durumSerisi.Label.Border.Visibility = DefaultBoolean.False;
        _durumGrafigi.Series.Add(durumSerisi);
        _durumGrafigi.Legend.Visibility = DefaultBoolean.True;
        _durumGrafigi.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.RightOutside;
        _durumGrafigi.Legend.AlignmentVertical = LegendAlignmentVertical.Center;

        // 2. Oda Tipine Göre Gelir Sütun Grafiği (Bar)
        _tipGrafigi.Series.Clear();
        var aktifler = _servis.Rezervasyonlar.Where(r => !r.IptalEdildi && r.Durum != RezervasyonDurumu.IptalEdildi).ToList();
        var tipSerisi = new Series("Gelir", ViewType.Bar);
        var tipler = new (string Ad, Color Renk)[]
        {
            ("Standart", Tema.Mavi),
            ("Deluxe", Tema.Mor),
            ("Aile", Tema.Turkuaz),
            ("Suit", Tema.Kehribar)
        };
        foreach (var (ad, renk) in tipler)
        {
            var gelir = aktifler.Where(r => r.Oda.TipAdi == ad).Sum(r => r.Tutar);
            tipSerisi.Points.Add(new SeriesPoint(ad, (double)gelir) { Color = renk });
        }
        if (tipSerisi.View is SideBySideBarSeriesView bView)
        {
            bView.BarWidth = 0.55;
            bView.Border.Visibility = DefaultBoolean.False;
            bView.FillStyle.FillMode = DevExpress.XtraCharts.FillMode.Solid;
        }
        tipSerisi.LabelsVisibility = DefaultBoolean.True;
        tipSerisi.Label.TextPattern = "{V:N0} TL";
        tipSerisi.Label.TextColor = Tema.AcikYazi;
        tipSerisi.Label.BackColor = Color.Transparent;
        tipSerisi.Label.Border.Visibility = DefaultBoolean.False;
        _tipGrafigi.Series.Add(tipSerisi);
        _tipGrafigi.Legend.Visibility = DefaultBoolean.False;

        if (_tipGrafigi.Diagram is XYDiagram diyagram)
        {
            diyagram.DefaultPane.BackColor = Tema.KartArkaPlan;
            diyagram.DefaultPane.BorderVisible = false;
            diyagram.AxisX.Label.TextColor = Tema.AcikYazi;
            diyagram.AxisX.Color = Tema.KartKenarlik;
            diyagram.AxisY.Label.TextColor = Tema.IkincilYazi;
            diyagram.AxisY.Color = Tema.KartKenarlik;
            diyagram.AxisY.GridLines.Color = Tema.KartKenarlik;
        }

        // 3. Yaklaşan ve Devam Eden Rezervasyonlar
        _yaklasanTablosu.DataSource = aktifler
            .Where(r => r.Durum != RezervasyonDurumu.CikisYapildi && r.Cikis >= bugun)
            .OrderBy(r => r.Giris)
            .Select(RezervasyonSatiriYap)
            .ToList();
    }

    private void OdaAraGuvenli()
    {
        try { OdaAra(); }
        catch (ArgumentException) { }
    }

    private void OdaAra(decimal? enFazlaGecelik = null, string? zorunluTip = null, bool? tamKapasite = null)
    {
        var giris = DateOnly.FromDateTime(_giris.DateTime);
        var cikis = DateOnly.FromDateTime(_cikis.DateTime);
        if (giris < DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Giriş tarihi geçmişte olamaz.");

        var gece = cikis.DayNumber - giris.DayNumber;
        var tipSecimi = zorunluTip ?? _tipFiltre.Text;
        var tamKap = tamKapasite ?? _tamKapasite.Checked;

        var odalar = _servis.MusaitOdalar(giris, cikis, (int)_kisi.Value, tamKap)
            .Where(o => enFazlaGecelik is null || o.GecelikFiyat <= enFazlaGecelik)
            .Where(o => string.IsNullOrEmpty(tipSecimi) || tipSecimi == "Tümü" || o.TipAdi == tipSecimi)
            .Select(o => new OdaSatiri(o.Numara, o.TipAdi, o.Kat, o.Kapasite, o.Ozellikler,
                                       o.GecelikFiyat, o.UcretHesapla(gece), o))
            .ToList();

        _odaTablosu.DataSource = odalar;
        _asistanOdaTablosu.DataSource = odalar;
        _arananGiris = giris;
        _arananCikis = cikis;
        _odaSayacRozeti.Text = $"  {odalar.Count} oda  ";
        SeciliOdaRozetiniGuncelle();
    }

    private void KayitliMisafirListesiniYenile()
    {
        _kayitliMisafirListesi = _servis.Misafirler.ToList();
        _kayitliMisafir.Properties.Items.BeginUpdate();
        _kayitliMisafir.Properties.Items.Clear();
        _kayitliMisafir.Properties.Items.Add("+ Yeni Misafir");
        foreach (var m in _kayitliMisafirListesi)
            _kayitliMisafir.Properties.Items.Add($"{m.AdSoyad} ({m.Eposta})");
        _kayitliMisafir.Properties.Items.EndUpdate();
        _kayitliMisafir.SelectedIndex = 0;
    }

    private void KayitliMisafirSecildi()
    {
        var idx = _kayitliMisafir.SelectedIndex - 1;
        if (idx < 0 || idx >= _kayitliMisafirListesi.Count)
        {
            _adSoyad.Properties.ReadOnly = false;
            _eposta.Properties.ReadOnly = false;
            _telefon.Properties.ReadOnly = false;
            _adSoyad.Text = "";
            _eposta.Text = "";
            _telefon.Text = "";
            return;
        }
        var m = _kayitliMisafirListesi[idx];
        _adSoyad.Text = m.AdSoyad;
        _eposta.Text = m.Eposta;
        _telefon.Text = m.Telefon;
        _adSoyad.Properties.ReadOnly = true;
        _eposta.Properties.ReadOnly = true;
        _telefon.Properties.ReadOnly = true;
    }

    private void OdaYonetiminiYenile()
    {
        var bugun = DateOnly.FromDateTime(DateTime.Today);
        var aktifler = _servis.Rezervasyonlar
            .Where(r => !r.IptalEdildi && r.Durum != RezervasyonDurumu.IptalEdildi && r.Durum != RezervasyonDurumu.CikisYapildi)
            .ToList();
        var filtre = _odaDurumFiltre.Text;

        var satirlar = _servis.Odalar
            .Select(o =>
            {
                var durumMetni = OdaDurumMetni(o.Durum);
                var bugunDolu = aktifler.Any(r => r.Oda == o && (r.Durum == RezervasyonDurumu.GirisYapildi || (r.Giris <= bugun && bugun < r.Cikis)));
                return new OdaYonetimSatiri(
                    o.Numara, o.TipAdi, o.Kat, o.Kapasite, o.Ozellikler,
                    o.GecelikFiyat, durumMetni, bugunDolu ? "Dolu" : "Boş", o);
            })
            .Where(s => filtre == "Tümü" || s.Durum == filtre)
            .ToList();

        _odaYonetimTablosu.DataSource = satirlar;
        _odaYonetimRozet.Text = $"  {satirlar.Count} / {_servis.Odalar.Count} Oda  ";
        SeciliOdaDuzenlemeyiDoldur();
    }

    private void SeciliOdaDuzenlemeyiDoldur()
    {
        if (_odaYonetimView.GetFocusedRow() is not OdaYonetimSatiri s)
        {
            _duzenleOdaBaslik.Text = "  Seçili oda yok  ";
            return;
        }
        _duzenleOdaBaslik.Text = $"  Oda {s.OdaNo} ({s.Tip})  ";
        _duzenleKat.Value = s.Kat;
        _duzenleFiyat.Value = s.GecelikFiyat;
        _duzenleOzellik.Text = s.Ozellikler;
    }

    private void SeciliOdaDurumuDegistir(OdaDurumu yeniDurum)
    {
        if (_odaYonetimView.GetFocusedRow() is not OdaYonetimSatiri s)
            throw new InvalidOperationException("Önce tablodan bir oda seçin.");

        _servis.OdaDurumuDegistir(s.Kaynak, yeniDurum);
        TumEkranlariYenile();
    }

    private void SeciliOdayiGuncelle()
    {
        if (_odaYonetimView.GetFocusedRow() is not OdaYonetimSatiri s)
            throw new InvalidOperationException("Önce tablodan bir oda seçin.");

        _servis.OdaGuncelle(s.Kaynak, _duzenleFiyat.Value, (int)_duzenleKat.Value, _duzenleOzellik.Text);
        TumEkranlariYenile();
        XtraMessageBox.Show(this, $"Oda {s.OdaNo} güncellendi.", "Oda Yönetimi");
    }

    private void SeciliOdayiSil()
    {
        if (_odaYonetimView.GetFocusedRow() is not OdaYonetimSatiri s)
            throw new InvalidOperationException("Önce silinecek odayı seçin.");

        var cevap = XtraMessageBox.Show(this, $"Oda {s.OdaNo} ({s.Tip}) kalıcı olarak silinsin mi?",
            "Oda Silme Onayı", MessageBoxButtons.YesNo);
        if (cevap != DialogResult.Yes) return;

        _servis.OdaSil(s.Kaynak);
        TumEkranlariYenile();
        XtraMessageBox.Show(this, $"Oda {s.OdaNo} silindi.", "Oda Yönetimi");
    }

    private void YeniOdaEkle()
    {
        var oda = _servis.OdaEkle(
            (int)_yeniOdaNo.Value,
            _yeniOdaTip.Text,
            _yeniOdaFiyat.Value,
            (int)_yeniOdaKat.Value,
            _yeniOdaOzellik.Text);

        _yeniOdaNo.Value = oda.Numara + 1;
        _yeniOdaOzellik.Text = "";
        TumEkranlariYenile();
        XtraMessageBox.Show(this, $"Oda {oda.Numara} ({oda.TipAdi}) eklendi.", "Oda Yönetimi");
    }

    private async Task AsistanaSor(SimpleButton dugme)
    {
        dugme.Enabled = false;
        var oncekiYazi = dugme.Text;
        dugme.Text = "Aranıyor...";
        _asistanOlcutEtiketi.Text = "⏳ Gemini asistanı isteğinizi çözümlüyor...";
        try
        {
            var anahtar = Environment.GetEnvironmentVariable("GEMINI_API_KEY")
                          ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY", EnvironmentVariableTarget.User);
            if (string.IsNullOrWhiteSpace(anahtar))
                throw new InvalidOperationException("GEMINI_API_KEY ortam değişkeni bulunamadı.");

            var olcut = await new GeminiAsistani(_http, anahtar.Trim())
                .CozumleAsync(_cumle.Text, DateOnly.FromDateTime(DateTime.Today));

            _giris.DateTime = olcut.Giris.ToDateTime(TimeOnly.MinValue);
            _cikis.DateTime = olcut.Cikis.ToDateTime(TimeOnly.MinValue);
            _kisi.Value = olcut.KisiSayisi;
            _tamKapasite.Checked = olcut.TamKapasite;
            _tipFiltre.SelectedItem = olcut.OdaTipi ?? "Tümü";

            OdaAra(olcut.EnFazlaGecelik, olcut.OdaTipi ?? "Tümü", olcut.TamKapasite);

            var gece = olcut.Cikis.DayNumber - olcut.Giris.DayNumber;
            var butce = olcut.EnFazlaGecelik is { } f ? $"{f:N0} TL altı" : "bütçe sınırı yok";
            var tipYazi = olcut.OdaTipi ?? "Tüm tipler";
            var kapYazi = olcut.TamKapasite ? $"{olcut.KisiSayisi} kişilik (tam)" : $"{olcut.KisiSayisi}+ kişi";
            _asistanOlcutEtiketi.Text =
                $"✓ {olcut.Giris:dd.MM.yyyy} – {olcut.Cikis:dd.MM.yyyy} ({gece} gece)  •  {kapYazi}  •  {tipYazi}  •  {butce}  •  {_asistanOdaView.DataRowCount} oda";

            if (_asistanOdaView.DataRowCount == 0)
                XtraMessageBox.Show(this, "Bu ölçütlere uygun boş oda yok.", "Asistan");
        }
        catch (Exception ex)
        {
            _asistanOlcutEtiketi.Text = $"⚠ {ex.Message}";
            XtraMessageBox.Show(this, ex.Message, "Uyarı");
        }
        finally
        {
            dugme.Text = oncekiYazi;
            dugme.Enabled = true;
        }
    }

    private void AsistanOdasiniSecVeGec()
    {
        if (_asistanOdaView.GetFocusedRow() is OdaSatiri secilen)
        {
            var satirIndeksi = _odaView.LocateByValue(nameof(OdaSatiri.OdaNo), secilen.OdaNo);
            if (satirIndeksi >= 0)
                _odaView.FocusedRowHandle = satirIndeksi;
        }
        SeciliOdaRozetiniGuncelle();
        SayfaSec(1);
    }

    private void RezerveEt()
    {
        if (_odaView.GetFocusedRow() is not OdaSatiri satir)
            throw new InvalidOperationException("Önce listeden bir oda seçin.");

        var idx = _kayitliMisafir.SelectedIndex - 1;
        var misafir = idx >= 0 && idx < _kayitliMisafirListesi.Count
            ? _kayitliMisafirListesi[idx]
            : new Misafir(_adSoyad.Text, _eposta.Text, _telefon.Text);

        IOdemeYontemi odeme = _odeme.Text == "Kart" ? new SahteKartOdeme(50000m) : new NakitOdeme();
        var rez = _servis.RezervasyonYap(satir.Kaynak, misafir, _arananGiris, _arananCikis, odeme);

        XtraMessageBox.Show(this, $"Oda {rez.Oda.Numara} ayrıldı. Tutar: {rez.Tutar:N0} TL", "Rezervasyon");
        _kayitliMisafir.SelectedIndex = 0;
        _adSoyad.Text = "";
        _eposta.Text = "";
        _telefon.Text = "";
        TumEkranlariYenile();
    }

    private void CheckInYap()
    {
        if (_rezView.GetFocusedRow() is not RezervasyonSatiri satir)
            throw new InvalidOperationException("Önce listeden bir rezervasyon seçin.");
        _servis.CheckInYap(satir.Kaynak);
        TumEkranlariYenile();
        XtraMessageBox.Show(this, $"Oda {satir.OdaNo} ({satir.Misafir}) için check-in tamamlandı.", "Check-in");
    }

    private void CheckOutYap()
    {
        if (_rezView.GetFocusedRow() is not RezervasyonSatiri satir)
            throw new InvalidOperationException("Önce listeden bir rezervasyon seçin.");
        var cevap = XtraMessageBox.Show(this,
            $"Oda {satir.OdaNo} ({satir.Misafir}) için check-out yapılsın mı?\nToplam Tutar: {satir.Tutar:N0} TL\n(Oda otomatik olarak Temizlikte durumuna alınacaktır.)",
            "Check-out Onayı", MessageBoxButtons.YesNo);
        if (cevap != DialogResult.Yes) return;

        _servis.CheckOutYap(satir.Kaynak);
        TumEkranlariYenile();
        XtraMessageBox.Show(this, $"Check-out tamamlandı. Oda {satir.OdaNo} temizlik sırasına alındı.", "Check-out");
    }

    private void EkstraHarcamaUygula(string aciklama, decimal tutar)
    {
        try
        {
            if (_rezView.GetFocusedRow() is not RezervasyonSatiri satir)
                throw new InvalidOperationException("Önce ekstra eklenecek rezervasyonu seçin.");
            _servis.EkstraHarcamaEkle(satir.Kaynak, aciklama, tutar);
            _ekstraAciklama.Text = "";
            TumEkranlariYenile();
            XtraMessageBox.Show(this, $"'{aciklama}' ({tutar:N0} TL) Oda {satir.OdaNo} hesabına eklendi.", "Ekstra Harcama");
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            XtraMessageBox.Show(this, ex.Message, "Uyarı");
        }
    }

    private void FaturaOzetiGoster()
    {
        if (_rezView.GetFocusedRow() is not RezervasyonSatiri satir)
            throw new InvalidOperationException("Fatura özeti için bir rezervasyon seçin.");

        var r = satir.Kaynak;
        var satirlar = new List<string>
        {
            $"Misafir: {r.Misafir.AdSoyad} ({r.Misafir.Eposta})",
            $"Oda: {r.Oda.Numara} - {r.Oda.TipAdi} ({r.GeceSayisi} gece)",
            $"Tarih: {r.Giris:dd.MM.yyyy} → {r.Cikis:dd.MM.yyyy}",
            $"Durum: {RezDurumMetni(r.Durum)}",
            "----------------------------------------",
            $"Konaklama Tutarı: {r.KonaklamaTutari:N0} TL"
        };
        if (r.Ekstralar.Count > 0)
        {
            satirlar.Add("Ekstra Harcamalar:");
            foreach (var e in r.Ekstralar)
                satirlar.Add($"  • {e.Aciklama} ({e.Tarih:dd.MM HH:mm}): {e.Tutar:N0} TL");
            satirlar.Add($"Ekstra Toplam: {r.EkstraToplam:N0} TL");
        }
        else
        {
            satirlar.Add("Ekstra Harcama: Yok");
        }
        satirlar.Add("========================================");
        satirlar.Add($"GENEL TOPLAM: {r.Tutar:N0} TL");

        XtraMessageBox.Show(this, string.Join(Environment.NewLine, satirlar), $"Fatura Özeti — Oda {r.Oda.Numara}");
    }

    private void IptalEt()
    {
        if (_rezView.GetFocusedRow() is not RezervasyonSatiri satir || satir.Kaynak.IptalEdildi)
            throw new InvalidOperationException("İptal edilecek aktif bir rezervasyon seçin.");

        var cevap = XtraMessageBox.Show(this, $"Oda {satir.OdaNo} rezervasyonu iptal edilsin mi?",
                                        "İptal", MessageBoxButtons.YesNo);
        if (cevap != DialogResult.Yes) return;

        _servis.IptalEt(satir.Kaynak);
        TumEkranlariYenile();
    }

    private void RezervasyonlariYenile()
    {
        var tumListe = _servis.Rezervasyonlar
            .OrderByDescending(r => r.Giris)
            .Select(RezervasyonSatiriYap)
            .ToList();

        var filtre = _rezDurumFiltre.Text;
        _rezTablosu.DataSource = tumListe
            .Where(r => filtre == "Tümü" || r.Durum == filtre)
            .ToList();

        var aktif = tumListe.Count(r => r.Kaynak.Durum is RezervasyonDurumu.Onayli or RezervasyonDurumu.GirisYapildi);
        var cikis = tumListe.Count(r => r.Kaynak.Durum == RezervasyonDurumu.CikisYapildi);
        var iptal = tumListe.Count(r => r.Kaynak.IptalEdildi || r.Kaynak.Durum == RezervasyonDurumu.IptalEdildi);
        _rezOzetRozeti.Text = $"  {aktif} Aktif • {cikis} Çıkış • {iptal} İptal  ";
        SeciliRezEkstraOzetiniGuncelle();
    }

    private void SeciliRezEkstraOzetiniGuncelle()
    {
        if (_rezView.GetFocusedRow() is not RezervasyonSatiri s)
        {
            _seciliRezEkstraOzet.Text = "  Rezervasyon seçin  ";
            _ekstraTablosu.DataSource = new List<EkstraSatiri>();
            return;
        }
        _seciliRezEkstraOzet.Text =
            $"  Oda {s.OdaNo}  •  {s.Kaynak.Ekstralar.Count} ekstra ({s.Ekstra:N0} TL)  •  Toplam: {s.Tutar:N0} TL  ";
        _ekstraTablosu.DataSource = s.Kaynak.Ekstralar
            .OrderByDescending(e => e.Tarih)
            .Select(e => new EkstraSatiri(e.Aciklama, e.Tutar, e.Tarih, e))
            .ToList();
    }

    private void SeciliEkstrayiSil()
    {
        if (_rezView.GetFocusedRow() is not RezervasyonSatiri rezSatiri)
            throw new InvalidOperationException("Önce bir rezervasyon seçin.");
        if (_ekstraView.GetFocusedRow() is not EkstraSatiri ekstraSatiri)
            throw new InvalidOperationException("Önce silinecek ekstra harcamayı seçin.");

        _servis.EkstraHarcamaSil(rezSatiri.Kaynak, ekstraSatiri.Kaynak);
        TumEkranlariYenile();
    }

    private void MisafirleriYenile()
    {
        var aranan = _misafirArama.Text.Trim();
        var satirlar = _servis.Misafirler
            .Where(m => string.IsNullOrEmpty(aranan) ||
                        m.AdSoyad.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                        m.Eposta.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                        m.Telefon.Contains(aranan, StringComparison.OrdinalIgnoreCase) ||
                        m.TcKimlik.Contains(aranan, StringComparison.OrdinalIgnoreCase))
            .Select(m =>
            {
                var gecmis = _servis.MisafirGecmisi(m);
                var gecerliler = gecmis.Where(r => !r.IptalEdildi && r.Durum != RezervasyonDurumu.IptalEdildi).ToList();
                return new MisafirSatiri(
                    m.AdSoyad, m.Eposta, m.Telefon, m.TcKimlik,
                    gecerliler.Count, gecerliler.Sum(r => r.Tutar), m.Notlar, m);
            })
            .ToList();

        _misafirTablosu.DataSource = satirlar;
        _misafirSayacRozet.Text = $"  {satirlar.Count} / {_servis.Misafirler.Count} Misafir  ";
        SeciliMisafiriYukle();
    }

    private void SeciliMisafiriYukle()
    {
        if (_misafirView.GetFocusedRow() is not MisafirSatiri s)
        {
            _seciliMisafirBaslik.Text = "  Seçili misafir yok  ";
            _misafirGecmisTablosu.DataSource = new List<RezervasyonSatiri>();
            return;
        }
        var m = s.Kaynak;
        _seciliMisafirBaslik.Text = $"  {m.AdSoyad} ({s.KonaklamaSayisi} konaklama)  ";
        _mAdSoyad.Text = m.AdSoyad;
        _mEposta.Text = m.Eposta;
        _mTelefon.Text = m.Telefon;
        _mTc.Text = m.TcKimlik;
        _mNotlar.Text = m.Notlar;
        _misafirGecmisTablosu.DataSource = _servis.MisafirGecmisi(m).Select(RezervasyonSatiriYap).ToList();
    }

    private void YeniMisafirEkle()
    {
        var m = _servis.MisafirEkle(_mAdSoyad.Text, _mEposta.Text, _mTelefon.Text, _mTc.Text, _mNotlar.Text);
        _mAdSoyad.Text = _mEposta.Text = _mTelefon.Text = _mTc.Text = _mNotlar.Text = "";
        TumEkranlariYenile();
        XtraMessageBox.Show(this, $"Misafir '{m.AdSoyad}' kaydedildi.", "Misafirler");
    }

    private void SeciliMisafiriGuncelle()
    {
        if (_misafirView.GetFocusedRow() is not MisafirSatiri s)
            throw new InvalidOperationException("Önce tablodan bir misafir seçin.");
        _servis.MisafirGuncelle(s.Kaynak, _mAdSoyad.Text, _mEposta.Text, _mTelefon.Text, _mTc.Text, _mNotlar.Text);
        TumEkranlariYenile();
        XtraMessageBox.Show(this, $"Misafir '{s.Kaynak.AdSoyad}' güncellendi.", "Misafirler");
    }

    private void SeciliMisafiriSil()
    {
        if (_misafirView.GetFocusedRow() is not MisafirSatiri s)
            throw new InvalidOperationException("Önce silinecek misafiri seçin.");

        var cevap = XtraMessageBox.Show(this,
            $"'{s.AdSoyad}' adlı misafir kalıcı olarak silinsin mi?",
            "Misafir Silme Onayı", MessageBoxButtons.YesNo);
        if (cevap != DialogResult.Yes) return;

        _servis.MisafirSil(s.Kaynak);
        _mAdSoyad.Text = _mEposta.Text = _mTelefon.Text = _mTc.Text = _mNotlar.Text = "";
        TumEkranlariYenile();
        XtraMessageBox.Show(this, $"Misafir '{s.AdSoyad}' silindi.", "Misafirler");
    }

    private static RezervasyonSatiri RezervasyonSatiriYap(Rezervasyon r) => new(
        r.Oda.Numara, r.Oda.TipAdi, r.Misafir.AdSoyad,
        r.Giris.ToDateTime(TimeOnly.MinValue), r.Cikis.ToDateTime(TimeOnly.MinValue),
        r.GeceSayisi, r.KonaklamaTutari, r.EkstraToplam, r.Tutar,
        RezDurumMetni(r.IptalEdildi ? RezervasyonDurumu.IptalEdildi : r.Durum), r);

    private static string OdaDurumMetni(OdaDurumu d) => d switch
    {
        OdaDurumu.Temizlikte => "Temizlikte",
        OdaDurumu.Bakimda => "Bakımda",
        _ => "Müsait"
    };

    private static string RezDurumMetni(RezervasyonDurumu d) => d switch
    {
        RezervasyonDurumu.GirisYapildi => "Giriş Yapıldı",
        RezervasyonDurumu.CikisYapildi => "Çıkış Yapıldı",
        RezervasyonDurumu.IptalEdildi => "İptal",
        _ => "Onaylı"
    };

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

    // ==================== TABLO VE KONTROL YARDIMCILARI ====================
    private static (GridControl Tablo, GridView Gorunum) OdaAramaTablosuOlustur()
    {
        var (tablo, gorunum) = Tema.KaranlikTabloOlustur(
            Sutun(nameof(OdaSatiri.OdaNo), "Oda No", 76),
            Sutun(nameof(OdaSatiri.Tip), "Tip", 112),
            Sutun(nameof(OdaSatiri.Kat), "Kat", 55),
            Sutun(nameof(OdaSatiri.Kapasite), "Kapasite", 76),
            Sutun(nameof(OdaSatiri.Ozellikler), "Özellikler", 220),
            ParaSutunu(nameof(OdaSatiri.GecelikFiyat), "Gecelik"),
            ParaSutunu(nameof(OdaSatiri.ToplamTutar), "Toplam Tutar"));

        gorunum.CustomDrawCell += (_, e) =>
        {
            if (e.Column.FieldName != nameof(OdaSatiri.Tip)) return;
            var (arka, yazi, etiket) = Tema.OdaTipiStili(e.DisplayText);
            Tema.RozetHucresiCiz(e, etiket, arka, yazi);
        };
        gorunum.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName == nameof(OdaSatiri.ToplamTutar))
            {
                e.Appearance.ForeColor = Tema.ZumrutAcik;
                e.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
        };
        return (tablo, gorunum);
    }

    private static (GridControl Tablo, GridView Gorunum) OdaYonetimTablosuOlustur()
    {
        var (tablo, gorunum) = Tema.KaranlikTabloOlustur(
            Sutun(nameof(OdaYonetimSatiri.OdaNo), "Oda No", 75),
            Sutun(nameof(OdaYonetimSatiri.Tip), "Tip", 112),
            Sutun(nameof(OdaYonetimSatiri.Kat), "Kat", 55),
            Sutun(nameof(OdaYonetimSatiri.Kapasite), "Kapasite", 75),
            Sutun(nameof(OdaYonetimSatiri.Ozellikler), "Özellikler", 220),
            ParaSutunu(nameof(OdaYonetimSatiri.GecelikFiyat), "Gecelik Fiyat"),
            Sutun(nameof(OdaYonetimSatiri.Durum), "Oda Durumu", 118),
            Sutun(nameof(OdaYonetimSatiri.BugunDurum), "Bugün", 90));

        gorunum.CustomDrawCell += (_, e) =>
        {
            if (e.Column.FieldName == nameof(OdaYonetimSatiri.Tip))
            {
                var (arka, yazi, etiket) = Tema.OdaTipiStili(e.DisplayText);
                Tema.RozetHucresiCiz(e, etiket, arka, yazi);
            }
            else if (e.Column.FieldName == nameof(OdaYonetimSatiri.Durum))
            {
                var (arka, yazi, etiket) = e.DisplayText switch
                {
                    "Temizlikte" => (Tema.KehribarArka, Tema.KehribarAcik, "Temizlikte"),
                    "Bakımda" => (Tema.MercanArka, Tema.MercanAcik, "Bakımda"),
                    _ => (Tema.ZumrutArka, Tema.ZumrutAcik, "Müsait")
                };
                Tema.RozetHucresiCiz(e, etiket, arka, yazi);
            }
            else if (e.Column.FieldName == nameof(OdaYonetimSatiri.BugunDurum))
            {
                var dolu = e.DisplayText == "Dolu";
                Tema.RozetHucresiCiz(e, dolu ? "Dolu" : "Boş",
                    dolu ? Tema.MaviArka : Tema.YanMenuVurgu,
                    dolu ? Tema.MaviAcik : Tema.IkincilYazi);
            }
        };
        return (tablo, gorunum);
    }

    private static (GridControl Tablo, GridView Gorunum) RezervasyonTablosuOlustur()
    {
        var (tablo, gorunum) = Tema.KaranlikTabloOlustur(
            Sutun(nameof(RezervasyonSatiri.OdaNo), "Oda", 65),
            Sutun(nameof(RezervasyonSatiri.Tip), "Tip", 100),
            Sutun(nameof(RezervasyonSatiri.Misafir), "Misafir"),
            TarihSutunu(nameof(RezervasyonSatiri.Giris), "Giriş"),
            TarihSutunu(nameof(RezervasyonSatiri.Cikis), "Çıkış"),
            Sutun(nameof(RezervasyonSatiri.Gece), "Gece", 55),
            ParaSutunu(nameof(RezervasyonSatiri.Konaklama), "Konaklama"),
            ParaSutunu(nameof(RezervasyonSatiri.Ekstra), "Ekstra"),
            ParaSutunu(nameof(RezervasyonSatiri.Tutar), "Toplam"),
            Sutun(nameof(RezervasyonSatiri.Durum), "Durum", 118));

        gorunum.CustomDrawCell += (_, e) =>
        {
            if (e.Column.FieldName == nameof(RezervasyonSatiri.Tip))
            {
                var (arka, yazi, etiket) = Tema.OdaTipiStili(e.DisplayText);
                Tema.RozetHucresiCiz(e, etiket, arka, yazi);
            }
            else if (e.Column.FieldName == nameof(RezervasyonSatiri.Durum))
            {
                var (arka, yazi, etiket) = e.DisplayText switch
                {
                    "Giriş Yapıldı" => (Tema.ZumrutArka, Tema.ZumrutAcik, "Giriş Yapıldı"),
                    "Çıkış Yapıldı" => (Tema.MorArka, Tema.Mor, "Çıkış Yapıldı"),
                    "İptal" => (Tema.MercanArka, Tema.MercanAcik, "İptal"),
                    _ => (Tema.MaviArka, Tema.MaviAcik, "Onaylı")
                };
                Tema.RozetHucresiCiz(e, etiket, arka, yazi);
            }
        };
        gorunum.RowStyle += (_, e) =>
        {
            if (gorunum.GetRow(e.RowHandle) is RezervasyonSatiri r && r.Kaynak.IptalEdildi)
                e.Appearance.ForeColor = Tema.SolukYazi;
        };
        return (tablo, gorunum);
    }

    private static (GridControl Tablo, GridView Gorunum) MisafirTablosuOlustur()
    {
        var (tablo, gorunum) = Tema.KaranlikTabloOlustur(
            Sutun(nameof(MisafirSatiri.AdSoyad), "Ad Soyad", 160),
            Sutun(nameof(MisafirSatiri.Eposta), "E-posta", 180),
            Sutun(nameof(MisafirSatiri.Telefon), "Telefon", 125),
            Sutun(nameof(MisafirSatiri.TcKimlik), "TC Kimlik", 115),
            Sutun(nameof(MisafirSatiri.KonaklamaSayisi), "Konaklama", 90),
            ParaSutunu(nameof(MisafirSatiri.ToplamHarcama), "Toplam Harcama"),
            Sutun(nameof(MisafirSatiri.Notlar), "Notlar", 180));

        gorunum.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName == nameof(MisafirSatiri.ToplamHarcama))
            {
                e.Appearance.ForeColor = Tema.ZumrutAcik;
                e.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
        };
        return (tablo, gorunum);
    }

    private static (GridControl Tablo, GridView Gorunum) EkstraTablosuOlustur()
    {
        var (tablo, gorunum) = Tema.KaranlikTabloOlustur(
            Sutun(nameof(EkstraSatiri.Aciklama), "Harcama"),
            ParaSutunu(nameof(EkstraSatiri.Tutar), "Tutar"),
            TarihSutunu(nameof(EkstraSatiri.Tarih), "Tarih"));
        gorunum.RowHeight = 30;
        gorunum.ColumnPanelRowHeight = 28;
        return (tablo, gorunum);
    }

    private SimpleButton OrnekCipOlustur(string metin, SimpleButton sorDugmesi)
    {
        var cip = new SimpleButton
        {
            Text = metin,
            AutoSize = true,
            Height = 28,
            Cursor = Cursors.Hand,
            ButtonStyle = BorderStyles.NoBorder,
            Margin = new Padding(0, 0, 8, 0)
        };
        cip.LookAndFeel.UseDefaultLookAndFeel = false;
        cip.LookAndFeel.Style = LookAndFeelStyle.Flat;
        cip.Appearance.BackColor = Tema.YapayZekaArka;
        cip.Appearance.ForeColor = Tema.YapayZekaAcik;
        cip.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        cip.Appearance.Options.UseBackColor = true;
        cip.Appearance.Options.UseForeColor = true;
        cip.Appearance.Options.UseFont = true;
        cip.AppearanceHovered.BackColor = Tema.YapayZekaKoyu;
        cip.AppearanceHovered.ForeColor = Color.White;
        cip.AppearanceHovered.Options.UseBackColor = true;
        cip.AppearanceHovered.Options.UseForeColor = true;
        cip.Click += (_, _) =>
        {
            _cumle.Text = metin;
            sorDugmesi.PerformClick();
        };
        return cip;
    }

    private static DateEdit TarihKutusuOlustur()
    {
        var tarih = new DateEdit { Width = 115 };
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

    private static SpinEdit SayiKutusuOlustur(int genislik, decimal min, decimal max, decimal deger)
    {
        var kutu = new SpinEdit { Width = genislik };
        kutu.Properties.MinValue = min;
        kutu.Properties.MaxValue = max;
        kutu.Properties.IsFloatValue = false;
        kutu.Properties.AllowNullInput = DefaultBoolean.False;
        kutu.Value = deger;
        return kutu;
    }

    private static ComboBoxEdit AcilirListeOlustur(int genislik, params object[] ogeler)
    {
        var liste = new ComboBoxEdit { Width = genislik };
        liste.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        liste.Properties.Items.AddRange(ogeler);
        if (ogeler.Length > 0) liste.SelectedIndex = 0;
        return liste;
    }

    private static GridColumn Sutun(string alan, string baslik, int genislik = 0)
    {
        var sutun = new GridColumn { FieldName = alan, Caption = baslik, Visible = true };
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
        dugme.Height = 42;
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
            Height = 22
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
            if (kontrol is not LabelControl && kontrol is not CheckEdit)
                kontrol.Margin = new Padding(0, 0, 10, 0);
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
        etiket.Appearance.ForeColor = Tema.IkincilYazi;
        etiket.Appearance.Options.UseFont = true;
        etiket.Appearance.Options.UseForeColor = true;
        return etiket;
    }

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
