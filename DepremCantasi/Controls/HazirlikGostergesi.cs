using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace DepremCantasi.Controls;

/// <summary>
/// Hazırlık yüzdesini gösteren yarım daire gösterge (hız göstergesi gibi).
/// Yay 12 dilime bölünür; yüzde kadar dilim dolu renkte çizilir, ibre yüzdeyi gösterir.
/// Hazır bir kontrol değil: Render metodunda çizgi ve dairelerle kendimiz çiziyoruz.
/// </summary>
public class HazirlikGostergesi : Control
{
    private const int DilimSayisi = 12;

    public static readonly StyledProperty<double> YuzdeProperty =
        AvaloniaProperty.Register<HazirlikGostergesi, double>(nameof(Yuzde));

    public static readonly StyledProperty<IBrush> DoluRenkProperty =
        AvaloniaProperty.Register<HazirlikGostergesi, IBrush>(nameof(DoluRenk), Brushes.Green);

    public static readonly StyledProperty<IBrush> BosRenkProperty =
        AvaloniaProperty.Register<HazirlikGostergesi, IBrush>(nameof(BosRenk), Brushes.LightGray);

    static HazirlikGostergesi()
    {
        // Bu özellikler değişince kontrol yeniden çizilsin.
        AffectsRender<HazirlikGostergesi>(YuzdeProperty, DoluRenkProperty, BosRenkProperty);
    }

    /// <summary>0 ile 100 arası.</summary>
    public double Yuzde
    {
        get => GetValue(YuzdeProperty);
        set => SetValue(YuzdeProperty, value);
    }

    public IBrush DoluRenk
    {
        get => GetValue(DoluRenkProperty);
        set => SetValue(DoluRenkProperty, value);
    }

    public IBrush BosRenk
    {
        get => GetValue(BosRenkProperty);
        set => SetValue(BosRenkProperty, value);
    }

    public override void Render(DrawingContext ciz)
    {
        double genislik = Bounds.Width, yukseklik = Bounds.Height;
        var merkez = new Point(genislik / 2, yukseklik - 6);
        double dis = Math.Min(genislik / 2, yukseklik - 6) - 6; // yayın dış yarıçapı
        double ic = dis * 0.68;                                  // dilimlerin başladığı yarıçap
        double kalinlik = Math.Max(4, dis * 0.13);

        double yuzde = Math.Clamp(Yuzde, 0, 100);
        int doluDilim = (int)Math.Round(yuzde / 100 * DilimSayisi);

        var doluKalem = new Pen(DoluRenk, kalinlik, lineCap: PenLineCap.Round);
        var bosKalem = new Pen(BosRenk, kalinlik, lineCap: PenLineCap.Round);

        // Açı: soldan (180°) sağa (360°) yarım daire. Ekranda y aşağı doğru arttığı için
        // sin negatif olunca nokta yukarıda kalır.
        for (int i = 0; i < DilimSayisi; i++)
        {
            double aci = Math.PI + (i + 0.5) * Math.PI / DilimSayisi;
            var bas = Nokta(merkez, ic + kalinlik / 2, aci);
            var son = Nokta(merkez, dis - kalinlik / 2, aci);
            ciz.DrawLine(i < doluDilim ? doluKalem : bosKalem, bas, son);
        }

        // İbre ve ortadaki göbek
        var koyu = new SolidColorBrush(Color.Parse("#0F172A"));
        var ibreKalemi = new Pen(koyu, 3, lineCap: PenLineCap.Round);
        double ibreAcisi = Math.PI + Math.PI * yuzde / 100;
        ciz.DrawLine(ibreKalemi, merkez, Nokta(merkez, ic - 8, ibreAcisi));
        ciz.DrawEllipse(koyu, null, merkez, 6, 6);
    }

    private static Point Nokta(Point merkez, double yaricap, double aci) =>
        new(merkez.X + yaricap * Math.Cos(aci), merkez.Y + yaricap * Math.Sin(aci));
}
