using System.Drawing.Drawing2D;
using System.IO;
using System.Text;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;

namespace Otel.Basit;

internal static class Tema
{
    public static readonly Color TuvalArkaPlan = Color.FromArgb(241, 245, 249);
    public static readonly Color YanMenuArkaPlan = Color.FromArgb(15, 23, 42);
    public static readonly Color YanMenuVurgu = Color.FromArgb(30, 41, 59);
    public static readonly Color YanMenuYazi = Color.FromArgb(203, 213, 225);

    public static readonly Color BaslikSol = Color.FromArgb(15, 118, 110);
    public static readonly Color BaslikSag = Color.FromArgb(14, 116, 144);
    public static readonly Color AltinVurgu = Color.FromArgb(245, 158, 11);

    public static readonly Color KartArkaPlan = Color.White;
    public static readonly Color KartKenarlik = Color.FromArgb(226, 232, 240);
    public static readonly Color KoyuYazi = Color.FromArgb(15, 23, 42);
    public static readonly Color IkincilYazi = Color.FromArgb(100, 116, 139);

    public static readonly Color Turkuaz = Color.FromArgb(13, 148, 136);
    public static readonly Color TurkuazKoyu = Color.FromArgb(15, 118, 110);
    public static readonly Color TurkuazAcik = Color.FromArgb(204, 251, 241);

    public static readonly Color YapayZeka = Color.FromArgb(79, 70, 229);
    public static readonly Color YapayZekaKoyu = Color.FromArgb(67, 56, 202);
    public static readonly Color YapayZekaArka = Color.FromArgb(248, 250, 255);

    public static readonly Color Zumrut = Color.FromArgb(5, 150, 105);
    public static readonly Color ZumrutKoyu = Color.FromArgb(4, 120, 87);
    public static readonly Color ZumrutAcik = Color.FromArgb(220, 252, 231);

    public static readonly Color Mercan = Color.FromArgb(225, 29, 72);
    public static readonly Color MercanKoyu = Color.FromArgb(190, 18, 60);
    public static readonly Color MercanAcik = Color.FromArgb(254, 226, 226);

    public static readonly Color KehribarKoyu = Color.FromArgb(180, 83, 9);
    public static readonly Color KehribarAcik = Color.FromArgb(254, 243, 199);

    public static readonly Color MaviKoyu = Color.FromArgb(3, 105, 161);
    public static readonly Color MaviAcik = Color.FromArgb(224, 242, 254);

    public static readonly SvgImage OtelIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M4 21V5a2 2 0 0 1 2-2h8a2 2 0 0 1 2 2v5h2a2 2 0 0 1 2 2v9h-2v-2H6v2H4Zm4-14v2h2V7H8Zm4 0v2h2V7h-2Zm-4 4v2h2v-2H8Zm4 0v2h2v-2h-2Zm-4 4v2h2v-2H8Zm4 0v2h2v-2h-2Zm4-3v5h2v-5h-2Z"/></svg>""");

    public static readonly SvgImage OdaAraIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M10 4a6 6 0 1 1 0 12 6 6 0 0 1 0-12Zm0 2a4 4 0 1 0 0 8 4 4 0 0 0 0-8Zm5.7 8.3 4.6 4.6-1.4 1.4-4.6-4.6 1.4-1.4Z"/></svg>""");

    public static readonly SvgImage TakvimIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M7 2h2v2h6V2h2v2h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2V2Zm12 8H5v10h14V10Zm0-4H5v2h14V6Zm-9 6h4v4h-4v-4Z"/></svg>""");

    public static readonly SvgImage YildizIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="m12 2 2.4 6.6L21 11l-6.6 2.4L12 20l-2.4-6.6L3 11l6.6-2.4L12 2Zm7 14 1 2.5L22.5 19.5 20 20.5 19 23l-1-2.5L15.5 19.5 18 18.5 19 16Z"/></svg>""");

    public static readonly SvgImage OnayIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="M9.5 16.6 4.8 12l-1.4 1.4 6.1 6 11.1-11-1.4-1.4-9.7 9.6Z"/></svg>""");

    public static readonly SvgImage IptalIkonu = SvgYukle(
        """<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24"><path fill="#FFFFFF" d="m12 10.6 4.9-4.9 1.4 1.4-4.9 4.9 4.9 4.9-1.4 1.4-4.9-4.9-4.9 4.9-1.4-1.4 4.9-4.9-4.9-4.9 1.4-1.4 4.9 4.9Z"/></svg>""");

    public static SvgImage SvgYukle(string svgXml)
    {
        using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svgXml));
        return SvgImage.FromStream(akis);
    }

    public static PanelControl KartOlustur(Color vurguRengi, Color? arkaPlan = null, int ustVurguKalinligi = 4)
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
            using var yol = YuvarlakYol(alan, 10);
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

    public static SimpleButton RenkliDugme(string metin, Color arka, Color uzerinde, SvgImage? ikon = null, int genislik = 0)
    {
        var dugme = new SimpleButton
        {
            Text = metin,
            Height = 36,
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
        var pillW = Math.Min(e.Bounds.Width - 12, (int)Math.Ceiling(boyut.Width) + 20);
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
