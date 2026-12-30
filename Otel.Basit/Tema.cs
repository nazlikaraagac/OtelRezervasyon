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
    // Koyu Modern (Dark Mode) yüksek kontrastlı palet
    public static readonly Color TuvalArkaPlan = Color.FromArgb(11, 17, 32);       // #0B1120
    public static readonly Color YanMenuArkaPlan = Color.FromArgb(15, 23, 42);     // #0F172A
    public static readonly Color YanMenuVurgu = Color.FromArgb(30, 41, 59);        // #1E293B
    public static readonly Color YanMenuYazi = Color.FromArgb(203, 213, 225);      // #CBD5E1

    public static readonly Color BaslikSol = Color.FromArgb(15, 23, 42);           // #0F172A
    public static readonly Color BaslikSag = Color.FromArgb(17, 45, 78);           // #112D4E
    public static readonly Color KartArkaPlan = Color.FromArgb(21, 30, 49);        // #151E31
    public static readonly Color KartAltArka = Color.FromArgb(26, 36, 58);         // #1A243A
    public static readonly Color KartKenarlik = Color.FromArgb(42, 56, 82);        // #2A3852

    public static readonly Color AcikYazi = Color.FromArgb(248, 250, 252);         // #F8FAFC
    public static readonly Color IkincilYazi = Color.FromArgb(148, 163, 184);      // #94A3B8
    public static readonly Color SolukYazi = Color.FromArgb(100, 116, 139);        // #64748B

    // Canlı vurgular
    public static readonly Color Turkuaz = Color.FromArgb(20, 184, 166);           // #14B8A6
    public static readonly Color TurkuazKoyu = Color.FromArgb(13, 148, 136);
    public static readonly Color TurkuazArka = Color.FromArgb(19, 78, 74);
    public static readonly Color TurkuazAcik = Color.FromArgb(94, 234, 212);

    public static readonly Color Mavi = Color.FromArgb(56, 189, 248);              // #38BDF8
    public static readonly Color MaviKoyu = Color.FromArgb(2, 132, 199);
    public static readonly Color MaviArka = Color.FromArgb(12, 74, 110);
    public static readonly Color MaviAcik = Color.FromArgb(125, 211, 252);

    public static readonly Color YapayZeka = Color.FromArgb(129, 140, 248);        // #818CF8
    public static readonly Color YapayZekaButon = Color.FromArgb(99, 102, 241);
    public static readonly Color YapayZekaKoyu = Color.FromArgb(79, 70, 229);
    public static readonly Color YapayZekaArka = Color.FromArgb(30, 27, 75);
    public static readonly Color YapayZekaAcik = Color.FromArgb(199, 210, 254);

    public static readonly Color Zumrut = Color.FromArgb(16, 185, 129);            // #10B981
    public static readonly Color ZumrutKoyu = Color.FromArgb(5, 150, 105);
    public static readonly Color ZumrutArka = Color.FromArgb(6, 78, 59);
    public static readonly Color ZumrutAcik = Color.FromArgb(110, 231, 183);

    public static readonly Color Kehribar = Color.FromArgb(245, 158, 11);          // #F59E0B
    public static readonly Color KehribarKoyu = Color.FromArgb(217, 119, 6);
    public static readonly Color KehribarArka = Color.FromArgb(120, 53, 15);
    public static readonly Color KehribarAcik = Color.FromArgb(253, 230, 138);

    public static readonly Color Mercan = Color.FromArgb(244, 63, 94);             // #F43F5E
    public static readonly Color MercanKoyu = Color.FromArgb(225, 29, 72);
    public static readonly Color MercanArka = Color.FromArgb(136, 19, 55);
    public static readonly Color MercanAcik = Color.FromArgb(253, 164, 175);

    public static readonly Color Mor = Color.FromArgb(192, 132, 252);              // #C084FC
    public static readonly Color MorArka = Color.FromArgb(88, 28, 135);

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

    public static SvgImage SvgYukle(string svgXml)
    {
        using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svgXml));
        return SvgImage.FromStream(akis);
    }

    public static PanelControl KartOlustur(Color vurguRengi, Color? arkaPlan = null, int ustVurguKalinligi = 3)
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
            using var yol = YuvarlakYol(alan, 12);
            using var firca = new SolidBrush(kart.Appearance.BackColor);
            e.Graphics.FillPath(firca, yol);

            if (ustVurguKalinligi > 0)
            {
                e.Graphics.SetClip(yol);
                using var vurgu = new SolidBrush(vurguRengi);
                e.Graphics.FillRectangle(vurgu, 0, 0, kart.Width, ustVurguKalinligi);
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
        kart.Padding = new Padding(16, 14, 16, 12);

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
        degerLbl.Appearance.Font = new Font("Segoe UI", 19f, FontStyle.Bold);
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
        dugme.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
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
            dugme.ImageOptions.SvgImageSize = new Size(16, 16);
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
            Height = 26,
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
        var pillW = Math.Min(e.Bounds.Width - 10, (int)Math.Ceiling(boyut.Width) + 20);
        var pillH = Math.Min(e.Bounds.Height - 10, 24);
        var x = e.Bounds.X + 8;
        var y = e.Bounds.Y + (e.Bounds.Height - pillH) / 2;
        var dikdortgen = new Rectangle(x, y, pillW, pillH);

        using var yol = YuvarlakYol(dikdortgen, pillH / 2);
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

        gorunum.Appearance.HeaderPanel.BackColor = YanMenuVurgu;
        gorunum.Appearance.HeaderPanel.ForeColor = IkincilYazi;
        gorunum.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        gorunum.Appearance.HeaderPanel.Options.UseBackColor = true;
        gorunum.Appearance.HeaderPanel.Options.UseForeColor = true;
        gorunum.Appearance.HeaderPanel.Options.UseFont = true;

        gorunum.Appearance.FocusedRow.BackColor = TurkuazArka;
        gorunum.Appearance.FocusedRow.ForeColor = AcikYazi;
        gorunum.Appearance.FocusedRow.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        gorunum.Appearance.FocusedRow.Options.UseBackColor = true;
        gorunum.Appearance.FocusedRow.Options.UseForeColor = true;
        gorunum.Appearance.FocusedRow.Options.UseFont = true;

        gorunum.Appearance.HideSelectionRow.BackColor = TurkuazArka;
        gorunum.Appearance.HideSelectionRow.ForeColor = AcikYazi;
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
        grafik.Legend.TextColor = YanMenuYazi;
        grafik.Legend.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        return grafik;
    }

    public static (Color Arka, Color Yazi, string Etiket) OdaTipiStili(string tip) => tip switch
    {
        "Suit" => (KehribarArka, KehribarAcik, "★ Suit"),
        "Deluxe" => (MorArka, Mor, "◆ Deluxe"),
        "Aile" => (TurkuazArka, TurkuazAcik, "● Aile"),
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
