using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace M_LOGITge25;

public partial class Kuusk : ContentPage
{
    Random rnd = new Random();
    public AbsoluteLayout abs = new AbsoluteLayout { BackgroundColor = Colors.LightPink };
  
    /// <summary>
    /// Teeb ruudu või ristküliku
    /// </summary>
    /// <param name="x">x kordinaat</param>
    /// <param name="y">y kordinaat</param>
    /// <param name="laius">ruudu laius</param>
    /// <param name="korgus">ruudu kõrgus</param>
    /// <param name="varv">ruudu värv</param>
    /// <param name="Nahtavus">ruudu nähtavus</param>
    public void Ruut(double x, double y, double laius, double korgus, Color varv, bool Nahtavus) 
	{
		BoxView kast = new BoxView { Color = varv, IsVisible = Nahtavus };
		AbsoluteLayout.SetLayoutBounds(kast, new Rect(x, y, laius, korgus));
		AbsoluteLayout.SetLayoutFlags(kast, AbsoluteLayoutFlags.PositionProportional);
        abs.Add(kast);
    }
    /// <summary>
    /// Teeb kolmnurga
    /// </summary>
    /// <param name="x">x kordinaat</param>
    /// <param name="y">y kordinaat</param>
    /// <param name="laius">kolmnurga laius</param>
    /// <param name="korgus">kolmnurga kõrgus</param>
    /// <param name="varv">kolmnurga värv</param>
    /// <param name="Nahtavus">kolmnurga nähtavus</param>
    public void Kolmnurk(double x, double y, double laius, double korgus, Color varv,bool Nahtavus) 
    {
        Polygon kolmnurk = new Polygon 
        {
            Points = new PointCollection
            {
                new Point(laius/2 ,0),
                new Point(0,korgus),
                new Point(laius,korgus)
            },
            Fill = varv,
            IsVisible = Nahtavus
        };

        AbsoluteLayout.SetLayoutBounds(kolmnurk, new Rect(x, y, laius, korgus));
        AbsoluteLayout.SetLayoutFlags(kolmnurk, AbsoluteLayoutFlags.PositionProportional);
        abs.Add(kolmnurk);
    }
    /// <summary>
    /// Teeb palli
    /// </summary>
    /// <param name="x">x kordinaat</param>
    /// <param name="y">y kordinaat</param>
    /// <param name="laius">palli laius</param>
    /// <param name="korgus">palli kõrgus</param>
    /// <param name="nahtavus">ka spall on nähtav või mitte</param>
    public void Pall(double x, double y, double laius, double korgus,bool nahtavus) 
    {
        int r = rnd.Next(256);
        int g = rnd.Next(256);
        int b = rnd.Next(256);

        Ellipse pall = new Ellipse
        {
            WidthRequest = laius,
            HeightRequest = korgus,
            Fill = new SolidColorBrush(Color.FromRgb(b, g, r)),
            Stroke = Colors.LightPink,
            StrokeThickness = 1,
            IsVisible = nahtavus
        };
        AbsoluteLayout.SetLayoutBounds(pall, new Rect(x, y, laius, korgus));
        AbsoluteLayout.SetLayoutFlags(pall, AbsoluteLayoutFlags.PositionProportional);
        abs.Add(pall);

    }


    public void JouluTuled() 
    {
    
    



    }

    /// <summary>
    /// Main progrm , ehitab kuuse ja sellele lisa elemendid
    /// </summary>
	public Kuusk()
	{
        // nähtavus asjade poolest
        bool EhteNahtavus = true;
        bool KuuseNahvtavus = true;
        double JouluTuledeNahtavus = 0.5;


        InitializeComponent();

        // kuusk 
        //   x    y laius korgus
		Ruut(0.5, 1,70,70,Colors.Red, KuuseNahvtavus);
        Kolmnurk(0.5, 1, 100, 70, Colors.Red,KuuseNahvtavus);
        Ruut(0.5, 0.9, 70, 150, Colors.SaddleBrown, KuuseNahvtavus);
        Kolmnurk(0.5, 0.7,400,160, Colors.DarkGreen,KuuseNahvtavus);
        Kolmnurk(0.5, 0.55, 350, 170, Colors.DarkGreen, KuuseNahvtavus);
        Kolmnurk(0.5, 0.4, 300, 190, Colors.DarkGreen, KuuseNahvtavus);
        //

        // Ehted
        Pall(0.3, 0.7, 20,20,EhteNahtavus);
        Pall(0.7, 0.61, 20, 20,EhteNahtavus);
        Pall(0.42, 0.52, 20, 20,EhteNahtavus);
        Pall(0.54, 0.41, 20, 20,EhteNahtavus);
        Pall(0.34, 0.62, 20, 20,EhteNahtavus);

        //Tuled 
        JouluTuled();

        //Kuuse näitamine
        Content = abs;
        
	}
}