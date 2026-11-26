using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace M_LOGITge25;

public partial class Kuusk : ContentPage
{
    Random rnd = new Random();
    public AbsoluteLayout abs = new AbsoluteLayout{BackgroundColor = Colors.LightPink };
    public void Ruut(double x, double y, double laius, double korgus, Color varv) 
	{
		BoxView kast = new BoxView { Color = varv };
		AbsoluteLayout.SetLayoutBounds(kast, new Rect(x, y, laius, korgus));
		AbsoluteLayout.SetLayoutFlags(kast, AbsoluteLayoutFlags.PositionProportional);
        abs.Add(kast);
    }

    public void Kolmnurk(double x, double y, double laius, double korgus, Color varv) 
    {
        Polygon kolmnurk = new Polygon 
        {
            Points = new PointCollection
            {
                new Point(laius/2 ,0),
                new Point(0,korgus),
                new Point(laius,korgus)
            },
            Fill = varv
        };

        AbsoluteLayout.SetLayoutBounds(kolmnurk, new Rect(x, y, laius, korgus));
        AbsoluteLayout.SetLayoutFlags(kolmnurk, AbsoluteLayoutFlags.PositionProportional);
        abs.Add(kolmnurk);
    }

    public void Pall(double x, double y, double laius, double korgus) 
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
        };
        AbsoluteLayout.SetLayoutBounds(pall, new Rect(x, y, laius, korgus));
        AbsoluteLayout.SetLayoutFlags(pall, AbsoluteLayoutFlags.PositionProportional);
        abs.Add(pall);

    }
	public Kuusk()
	{
		InitializeComponent();

        // kuusk 
		Ruut(0.5, 1,70,70,Colors.Red);
        Ruut(0.5, 0.9, 70, 150, Colors.SaddleBrown);
        Kolmnurk(0.5, 0.7,400,160, Colors.DarkGreen);
        Kolmnurk(0.5, 0.55, 350, 170, Colors.DarkGreen);
        Kolmnurk(0.5, 0.4, 300, 190, Colors.DarkGreen);
        //

        // Ehted
        Pall(0.3, 0.7, 20,20);




        //


        Content = abs;
	}
}