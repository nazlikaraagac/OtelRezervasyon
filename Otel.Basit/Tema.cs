using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace Otel.Basit;

internal static class Tema
{
    public static bool KoyuMod { get; private set; }

    public static void TemaUygula(bool koyuMod)
    {
        KoyuMod = koyuMod;
        WindowsFormsSettings.SetAccentColor(koyuMod
            ? Color.FromArgb(45, 212, 191)
            : Color.FromArgb(13, 148, 136));
        UserLookAndFeel.Default.SetSkinStyle(koyuMod
            ? SkinSvgPalette.WXI.Darkness
            : SkinSvgPalette.WXI.Default);
    }

    // Zemin, yan menü ve kart renkleri (Açık / Koyu dinamik)
    public static Color TuvalArkaPlan => KoyuMod ? Color.FromArgb(18, 22, 31) : Color.FromArgb(243, 246, 250);
    public static Color YanMenuArkaPlan => KoyuMod ? Color.FromArgb(13, 17, 23) : Color.FromArgb(20, 39, 61);
    public static Color YanMenuVurgu => KoyuMod ? Color.FromArgb(30, 41, 56) : Color.FromArgb(31, 58, 89);
    public static Color YanMenuYazi => KoyuMod ? Color.FromArgb(203, 213, 225) : Color.FromArgb(219, 231, 245);

    public static Color BaslikSol => KoyuMod ? Color.FromArgb(15, 41, 66) : Color.FromArgb(15, 118, 110);
    public static Color BaslikSag => KoyuMod ? Color.FromArgb(19, 78, 74) : Color.FromArgb(29, 78, 216);

    public static Color KartArkaPlan => KoyuMod ? Color.FromArgb(27, 34, 48) : Color.White;
    public static Color KartAltArka => KoyuMod ? Color.FromArgb(33, 42, 59) : Color.FromArgb(248, 250, 252);
    public static Color KartKenarlik => KoyuMod ? Color.FromArgb(48, 60, 82) : Color.FromArgb(220, 227, 236);

    public static Color AcikYazi => KoyuMod ? Color.FromArgb(241, 245, 249) : Color.FromArgb(15, 23, 42);
    public static Color IkincilYazi => KoyuMod ? Color.FromArgb(148, 163, 184) : Color.FromArgb(71, 85, 105);
    public static Color SolukYazi => KoyuMod ? Color.FromArgb(100, 116, 139) : Color.FromArgb(148, 163, 184);

    // Canlı vurgu renkleri (Açık ve Koyu modda yüksek kontrast)
    public static Color Turkuaz => KoyuMod ? Color.FromArgb(45, 212, 191) : Color.FromArgb(13, 148, 136);
    public static Color TurkuazKoyu => Color.FromArgb(15, 118, 110);
    public static Color TurkuazArka => KoyuMod ? Color.FromArgb(19, 78, 74) : Color.FromArgb(204, 251, 241);
    public static Color TurkuazAcik => KoyuMod ? Color.FromArgb(153, 246, 228) : Color.FromArgb(15, 118, 110);

    public static Color Mavi => KoyuMod ? Color.FromArgb(56, 189, 248) : Color.FromArgb(37, 99, 235);
    public static Color MaviKoyu => Color.FromArgb(29, 78, 216);
    public static Color MaviArka => KoyuMod ? Color.FromArgb(12, 74, 110) : Color.FromArgb(219, 234, 254);
    public static Color MaviAcik => KoyuMod ? Color.FromArgb(186, 230, 253) : Color.FromArgb(30, 64, 175);

    // Asistan için sıcak turuncu/mercan tonu (AI moru yerine sıcak ve canlı)
    public static Color YapayZeka => KoyuMod ? Color.FromArgb(251, 146, 60) : Color.FromArgb(234, 88, 12);
    public static Color YapayZekaButon => Color.FromArgb(234, 88, 12);
    public static Color YapayZekaKoyu => Color.FromArgb(194, 65, 12);
    public static Color YapayZekaArka => KoyuMod ? Color.FromArgb(67, 30, 14) : Color.FromArgb(255, 237, 213);
    public static Color YapayZekaAcik => KoyuMod ? Color.FromArgb(254, 215, 170) : Color.FromArgb(154, 52, 18);

    public static Color Zumrut => KoyuMod ? Color.FromArgb(52, 211, 153) : Color.FromArgb(5, 150, 105);
    public static Color ZumrutKoyu => Color.FromArgb(4, 120, 87);
    public static Color ZumrutArka => KoyuMod ? Color.FromArgb(6, 78, 59) : Color.FromArgb(209, 250, 229);
    public static Color ZumrutAcik => KoyuMod ? Color.FromArgb(167, 243, 208) : Color.FromArgb(6, 95, 70);

    public static Color Kehribar => KoyuMod ? Color.FromArgb(251, 191, 36) : Color.FromArgb(217, 119, 6);
    public static Color KehribarKoyu => Color.FromArgb(180, 83, 9);
    public static Color KehribarArka => KoyuMod ? Color.FromArgb(100, 48, 12) : Color.FromArgb(254, 243, 199);
    public static Color KehribarAcik => KoyuMod ? Color.FromArgb(253, 230, 138) : Color.FromArgb(146, 64, 14);

    public static Color Mercan => KoyuMod ? Color.FromArgb(251, 113, 133) : Color.FromArgb(225, 29, 72);
    public static Color MercanKoyu => Color.FromArgb(190, 18, 60);
    public static Color MercanArka => KoyuMod ? Color.FromArgb(110, 20, 45) : Color.FromArgb(255, 228, 230);
    public static Color MercanAcik => KoyuMod ? Color.FromArgb(254, 205, 211) : Color.FromArgb(159, 18, 57);

    public static Color Mor => KoyuMod ? Color.FromArgb(192, 132, 252) : Color.FromArgb(126, 34, 206);
    public static Color MorArka => KoyuMod ? Color.FromArgb(76, 29, 115) : Color.FromArgb(243, 232, 255);

    // Vektör SVG İkonlar
    public static readonly SvgImage OtelIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M4 21V5a2 2 0 0 1 2-2h8a2 2 0 0 1 2 2v5h2a2 2 0 0 1 2 2v9h-2v-2H6v2H4Zm4-14v2h2V7H8Zm4 0v2h2V7h-2Zm-4 4v2h2v-2H8Zm4 0v2h2v-2h-2Zm-4 4v2h2v-2H8Zm4 0v2h2v-2h-2Zm4-3v5h2v-5h-2Z"/></svg>""");

    public static readonly SvgImage PanelIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M3 13h8V3H3v10Zm0 8h8v-6H3v6Zm10 0h8V11h-8v10Zm0-18v6h8V3h-8Z"/></svg>""");

    public static readonly SvgImage OdaAraIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M10 4a6 6 0 1 1 0 12 6 6 0 0 1 0-12Zm0 2a4 4 0 1 0 0 8 4 4 0 0 0 0-8Zm5.7 8.3 4.6 4.6-1.4 1.4-4.6-4.6 1.4-1.4Z"/></svg>""");

    public static readonly SvgImage OdaYonetimIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M7 13c1.66 0 3-1.34 3-3S8.66 7 7 7s-3 1.34-3 3 1.34 3 3 3Zm12-6h-8v7H3V5H1v15h2v-3h18v3h2v-9c0-2.21-1.79-4-4-4Z"/></svg>""");

    public static readonly SvgImage TakvimIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M7 2h2v2h6V2h2v2h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2V2Zm12 8H5v10h14V10Zm0-4H5v2h14V6Zm-9 6h4v4h-4v-4Z"/></svg>""");

    public static readonly SvgImage YildizIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="m12 2 2.4 6.6L21 11l-6.6 2.4L12 20l-2.4-6.6L3 11l6.6-2.4L12 2Zm7 14 1 2.5L22.5 19.5 20 20.5 19 23l-1-2.5L15.5 19.5 18 18.5 19 16Z"/></svg>""");

    public static readonly SvgImage OnayIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M9.5 16.6 4.8 12l-1.4 1.4 6.1 6 11.1-11-1.4-1.4-9.7 9.6Z"/></svg>""");

    public static readonly SvgImage IptalIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="m12 10.6 4.9-4.9 1.4 1.4-4.9 4.9 4.9 4.9-1.4 1.4-4.9-4.9-4.9 4.9-1.4-1.4 4.9-4.9-4.9-4.9 1.4-1.4 4.9 4.9Z"/></svg>""");

    public static readonly SvgImage EkleIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M11 11V5h2v6h6v2h-6v6h-2v-6H5v-2h6Z"/></svg>""");

    public static readonly SvgImage MisafirIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M12 12a4 4 0 1 0-4-4 4 4 0 0 0 4 4Zm0 2c-3.33 0-8 1.67-8 5v2h16v-2c0-3.33-4.67-5-8-5Z"/></svg>""");

    public static readonly SvgImage FaturaIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M5 3h14a1 1 0 0 1 1 1v17l-3-2-2 2-3-2-3 2-2-2-3 2V4a1 1 0 0 1 1-1Zm3 5v2h8V8H8Zm0 4v2h8v-2H8Zm0 4v2h5v-2H8Z"/></svg>""");

    public static readonly SvgImage AyIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M12 3a9 9 0 1 0 9 9c0-.46-.04-.92-.1-1.36a5.39 5.39 0 0 1-4.4 2.26 5.4 5.4 0 0 1-3.14-9.8c-.44-.06-.9-.1-1.36-.1Z"/></svg>""");

    public static readonly SvgImage GunesIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M12 7a5 5 0 1 0 0 10 5 5 0 0 0 0-10Zm0-5h2v3h-2V2Zm0 17h2v3h-2v-3ZM2 11h3v2H2v-2Zm17 0h3v2h-3v-2ZM4.93 6.34l1.41-1.41 2.12 2.12-1.41 1.41-2.12-2.12Zm10.61 10.61 1.41-1.41 2.12 2.12-1.41 1.41-2.12-2.12Zm2.12-12.02 1.41 1.41-2.12 2.12-1.41-1.41 2.12-2.12ZM7.05 15.54l1.41 1.41-2.12 2.12-1.41-1.41 2.12-2.12Z"/></svg>""");

    public static SvgImage SvgYukle(string svgXml)
    {
        using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svgXml));
        return SvgImage.FromStream(akis);
    }

    public static PanelControl KartOlustur(Color vurguRengi, Color? arkaPlan = null, int solVurguKalinligi = 0)
    {
        var kart = new PanelControl
        {
            BorderStyle = BorderStyles.NoBorder,
            BackColor = arkaPlan ?? KartArkaPlan
        };
        kart.Appearance.BackColor = arkaPlan ?? KartArkaPlan;
        kart.Appearance.Options.UseBackColor = true;
        kart.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var alan = new Rectangle(0, 0, kart.Width - 1, kart.Height - 1);
            using var yol = YuvarlakYol(alan, 8);
            using var firca = new SolidBrush(kart.Appearance.BackColor);
            e.Graphics.FillPath(firca, yol);

            if (solVurguKalinligi > 0)
            {
                e.Graphics.SetClip(yol);
                using var vurgu = new SolidBrush(vurguRengi);
                e.Graphics.FillRectangle(vurgu, 0, 12, 4, Math.Max(0, kart.Height - 24));
                e.Graphics.ResetClip();
            }

            using var kalem = new Pen(KartKenarlik, 1f);
            e.Graphics.DrawPath(kalem, yol);
        };
        return kart;
    }

    public static (PanelControl Kart, LabelControl DegerEtiketi, LabelControl AltEtiket) KpiKartiOlustur(
        string baslik, Color vurgu)
    {
        var kart = KartOlustur(vurgu, KartArkaPlan, 4);
        kart.Dock = DockStyle.Fill;
        kart.Margin = new Padding(0, 0, 12, 0);
        kart.Padding = new Padding(18, 14, 16, 12);

        var baslikLbl = new LabelControl
        {
            Text = baslik.ToUpperInvariant(),
            Dock = DockStyle.Top,
            Height = 20
        };
        baslikLbl.Appearance.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
        baslikLbl.Appearance.ForeColor = IkincilYazi;
        baslikLbl.Appearance.Options.UseFont = true;
        baslikLbl.Appearance.Options.UseForeColor = true;

        var degerLbl = new LabelControl
        {
            Text = "0",
            Dock = DockStyle.Top,
            Height = 36
        };
        degerLbl.Appearance.Font = new Font("Segoe UI", 18.5f, FontStyle.Bold);
        degerLbl.Appearance.ForeColor = vurgu;
        degerLbl.Appearance.Options.UseFont = true;
        degerLbl.Appearance.Options.UseForeColor = true;

        var altLbl = new LabelControl
        {
            Text = "",
            Dock = DockStyle.Fill,
            AutoSizeMode = LabelAutoSizeMode.None
        };
        altLbl.Appearance.Font = new Font("Segoe UI", 8.5f);
        altLbl.Appearance.ForeColor = IkincilYazi;
        altLbl.Appearance.Options.UseFont = true;
        altLbl.Appearance.Options.UseForeColor = true;

        kart.Controls.AddRange(new Control[] { altLbl, degerLbl, baslikLbl });
        return (kart, degerLbl, altLbl);
    }

    public static SimpleButton RenkliDugme(string metin, Color arka, Color uzerinde, SvgImage? ikon = null, int genislik = 0)
    {
        var dugme = new SimpleButton
        {
            Text = metin,
            Height = 34,
            Cursor = Cursors.Hand,
            ButtonStyle = BorderStyles.NoBorder
        };
        if (genislik > 0) dugme.Width = genislik;
        else dugme.AutoSize = true;

        dugme.LookAndFeel.UseDefaultLookAndFeel = false;
        dugme.LookAndFeel.Style = LookAndFeelStyle.Flat;

        dugme.Appearance.BackColor = arka;
        dugme.Appearance.ForeColor = Color.White;
        dugme.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        dugme.Appearance.Options.UseBackColor = true;
        dugme.Appearance.Options.UseForeColor = true;
        dugme.Appearance.Options.UseFont = true;

        dugme.AppearanceHovered.BackColor = uzerinde;
        dugme.AppearanceHovered.ForeColor = Color.White;
        dugme.AppearanceHovered.Options.UseBackColor = true;
        dugme.AppearanceHovered.Options.UseForeColor = true;

        dugme.AppearancePressed.BackColor = uzerinde;
        dugme.AppearancePressed.ForeColor = Color.White;
        dugme.AppearancePressed.Options.UseBackColor = true;
        dugme.AppearancePressed.Options.UseForeColor = true;

        if (ikon is not null)
        {
            dugme.ImageOptions.SvgImage = ikon;
            dugme.ImageOptions.SvgImageSize = new Size(15, 15);
            dugme.ImageOptions.ImageToTextIndent = 8;
        }

        return dugme;
    }

    public static LabelControl Rozet(string metin, Color arka, Color yazi)
    {
        var etiket = new LabelControl
        {
            Text = $"  {metin}  ",
            AutoSizeMode = LabelAutoSizeMode.Horizontal,
            Height = 25,
            Padding = new Padding(4, 3, 4, 3)
        };
        etiket.Appearance.BackColor = arka;
        etiket.Appearance.ForeColor = yazi;
        etiket.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        etiket.Appearance.TextOptions.VAlignment = VertAlignment.Center;
        etiket.Appearance.Options.UseBackColor = true;
        etiket.Appearance.Options.UseForeColor = true;
        etiket.Appearance.Options.UseFont = true;
        return etiket;
    }

    public static void RozetHucresiCiz(RowCellCustomDrawEventArgs e, string metin, Color arka, Color yazi)
    {
        e.Appearance.FillRectangle(e.Cache, e.Bounds);
        var g = e.Cache.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using var yaziFirca = new SolidBrush(yazi);
        using var font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        var boyut = g.MeasureString(metin, font);
        var pillW = Math.Min(e.Bounds.Width - 10, (int)Math.Ceiling(boyut.Width) + 18);
        var pillH = Math.Min(e.Bounds.Height - 10, 23);
        var x = e.Bounds.X + 8;
        var y = e.Bounds.Y + (e.Bounds.Height - pillH) / 2;
        var dikdortgen = new Rectangle(x, y, pillW, pillH);

        using var yol = YuvarlakYol(dikdortgen, 5);
        using var dolgu = new SolidBrush(arka);
        g.FillPath(dolgu, yol);

        using var bicim = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(metin, font, yaziFirca, dikdortgen, bicim);
        e.Handled = true;
    }

    public static (GridControl Tablo, GridView Gorunum) KaranlikTabloOlustur(params GridColumn[] sutunlar)
    {
        var tablo = new GridControl { Dock = DockStyle.Fill };
        var gorunum = new GridView(tablo)
        {
            FocusRectStyle = DrawFocusRectStyle.RowFullFocus,
            RowHeight = 38,
            ColumnPanelRowHeight = 34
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

        gorunum.Appearance.Empty.BackColor = KartArkaPlan;
        gorunum.Appearance.Empty.Options.UseBackColor = true;

        gorunum.Appearance.Row.BackColor = KartArkaPlan;
        gorunum.Appearance.Row.ForeColor = AcikYazi;
        gorunum.Appearance.Row.Options.UseBackColor = true;
        gorunum.Appearance.Row.Options.UseForeColor = true;

        gorunum.Appearance.EvenRow.BackColor = KartAltArka;
        gorunum.Appearance.EvenRow.ForeColor = AcikYazi;
        gorunum.Appearance.EvenRow.Options.UseBackColor = true;
        gorunum.Appearance.EvenRow.Options.UseForeColor = true;

        gorunum.Appearance.HorzLine.BackColor = KartKenarlik;
        gorunum.Appearance.HorzLine.Options.UseBackColor = true;

        gorunum.Appearance.HeaderPanel.BackColor = KoyuMod ? YanMenuVurgu : Color.FromArgb(241, 245, 249);
        gorunum.Appearance.HeaderPanel.ForeColor = IkincilYazi;
        gorunum.Appearance.HeaderPanel.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        gorunum.Appearance.HeaderPanel.Options.UseBackColor = true;
        gorunum.Appearance.HeaderPanel.Options.UseForeColor = true;
        gorunum.Appearance.HeaderPanel.Options.UseFont = true;

        gorunum.Appearance.FocusedRow.BackColor = TurkuazArka;
        gorunum.Appearance.FocusedRow.ForeColor = KoyuMod ? Color.White : TurkuazKoyu;
        gorunum.Appearance.FocusedRow.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        gorunum.Appearance.FocusedRow.Options.UseBackColor = true;
        gorunum.Appearance.FocusedRow.Options.UseForeColor = true;
        gorunum.Appearance.FocusedRow.Options.UseFont = true;

        gorunum.Appearance.HideSelectionRow.BackColor = TurkuazArka;
        gorunum.Appearance.HideSelectionRow.ForeColor = KoyuMod ? Color.White : TurkuazKoyu;
        gorunum.Appearance.HideSelectionRow.Options.UseBackColor = true;
        gorunum.Appearance.HideSelectionRow.Options.UseForeColor = true;

        for (var i = 0; i < sutunlar.Length; i++)
            sutunlar[i].VisibleIndex = i;
        gorunum.Columns.AddRange(sutunlar);

        tablo.MainView = gorunum;
        tablo.ViewCollection.Add(gorunum);
        return (tablo, gorunum);
    }

    public static ChartControl KaranlikGrafikOlustur()
    {
        var grafik = new ChartControl
        {
            Dock = DockStyle.Fill,
            BackColor = KartArkaPlan,
            BorderOptions = { Visibility = DefaultBoolean.False }
        };
        grafik.Legend.BackColor = KartArkaPlan;
        grafik.Legend.Border.Visibility = DefaultBoolean.False;
        grafik.Legend.TextColor = IkincilYazi;
        grafik.Legend.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        return grafik;
    }

    public static (Color Arka, Color Yazi, string Etiket) OdaTipiStili(string tip) => tip switch
    {
        "Suit" => (KehribarArka, KehribarAcik, "Suit"),
        "Deluxe" => (MorArka, Mor, "Deluxe"),
        "Aile" => (TurkuazArka, TurkuazAcik, "Aile"),
        _ => (MaviArka, MaviAcik, "Standart")
    };

    public static GraphicsPath YuvarlakYol(Rectangle r, int yaricap)
    {
        var cap = yaricap * 2;
        var yol = new GraphicsPath();
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }
}
