using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace M_LOGITge25;

public partial class Kuusk : ContentPage
{
    Random rnd = new Random();

    public AbsoluteLayout KuuseKonteiner = new AbsoluteLayout
    {
        WidthRequest = 400,
        HeightRequest = 550,
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center
    };

    Label taht;

    Picker TegevusPicker;
    Button Kaivita;
    Label InfoLabel;
    Slider HeledusSlider;
    Stepper KiirusStepper;
    Label KiirusLabel;
    DatePicker KuupaevaPicker;
    TimePicker KellaPicker;

    List<Ellipse> pallid = new List<Ellipse>();
    List<Ellipse> Tuled = new List<Ellipse>();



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
        KuuseKonteiner.Add(kast);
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
            //pointide kaugused
            Points = new PointCollection
            {
                new Point(laius/2 ,0),
                new Point(0,korgus),
                new Point(laius,korgus)
            },
            //värv
            Fill = varv,
            //nähtavus
            IsVisible = Nahtavus
        };

        AbsoluteLayout.SetLayoutBounds(kolmnurk, new Rect(x, y, laius, korgus));
        AbsoluteLayout.SetLayoutFlags(kolmnurk, AbsoluteLayoutFlags.PositionProportional);
        KuuseKonteiner.Add(kolmnurk);
    }
    /// <summary>
    /// Teeb palli
    /// </summary>
    /// <param name="x">x kordinaat</param>
    /// <param name="y">y kordinaat</param>
    /// <param name="laius">palli laius</param>
    /// <param name="korgus">palli kõrgus</param>
    /// <param name="nahtavus">ka spall on nähtav või mitte</param>
    public void Pall(double x, double y, double laius, double korgus,bool nahtavus, bool OnTuli) 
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
        KuuseKonteiner.Add(pall);

        if (OnTuli)
        {
            Tuled.Add(pall);
        }
        else 
        {
            pallid.Add(pall);
        }

            
    }

    /// <summary>
    /// Teeb labeli millesse saab panna eri tekste
    /// </summary>
    /// <param name="x">x kordinaat</param>
    /// <param name="y">y kordinaat</param>
    /// <param name="tekst">tekst mida tahab tekstiväljal</param>
    /// <param name="suurus">Fondi suurus</param>
    /// <param name="varv">Dondi värv</param>
    /// <param name="nahtavus">teksti nähtavus</param>
    public void Silt(double x , double y , string tekst , double suurus, Color varv, bool nahtavus) 
    {
        Label silt = new Label
        {
            Text = tekst,
            FontSize = suurus,
            TextColor = varv,
            IsVisible = nahtavus
        };
        AbsoluteLayout.SetLayoutBounds(silt, new Rect(x, y, AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize));
        AbsoluteLayout.SetLayoutFlags(silt, AbsoluteLayoutFlags.PositionProportional);
        KuuseKonteiner.Add(silt);

        taht = silt;



    }

    /// <summary>
    /// Animeerib jõulu tuled mis on kuuse peal
    /// </summary>
    /// <returns></returns>
    public async Task JouluTuled() 
    {
        

        foreach (Ellipse tuli in Tuled)
        {
            tuli.IsVisible = true;
            tuli.Fill = Colors.Yellow;
            await tuli.FadeToAsync(0.2, 150); // Dim
            await tuli.FadeToAsync(1.0, 150); // Bright
        }

        // 2. Switch all lights to Color 2 (Red or Cyan)
        foreach (Ellipse tuli in Tuled)
        {
            tuli.Fill = Colors.Red;
            await tuli.FadeToAsync(0.2, 150); // Dim
            await tuli.FadeToAsync(1.0, 150); // Bright
        }
    }
    /// <summary>
    /// Teeb tuled mis on kuuse peal
    /// </summary>
    private void LooTuled()
    {
        Pall(0.50, 0.25, 12, 12, false, true);
        Pall(0.42, 0.38, 12, 12, false, true);
        Pall(0.58, 0.38, 12, 12, false, true);
        Pall(0.35, 0.52, 12, 12, false, true);
        Pall(0.65, 0.52, 12, 12, false, true);
        Pall(0.28, 0.66, 12, 12, false, true);
        Pall(0.72, 0.66, 12, 12, false, true);
    }



    /// <summary>
    /// Main progrm , ehitab kuuse ja sellele lisa elemendid
    /// </summary>
	public Kuusk()
	{
        // nähtavus asjade poolest
        bool EhteNahtavus = false;
        bool KuuseNahvtavus = true;
        double JouluTuledeNahtavus = 0.5;


        InitializeComponent();

        Grid mainGrid = new Grid
        {
            BackgroundColor = Colors.LightPink,
            RowDefinitions = 
            {
            new RowDefinition {Height = GridLength.Star },
            new RowDefinition {Height = GridLength.Auto }
            }


        };

        mainGrid.Add(KuuseKonteiner, 0, 0);


        // kuusk 
        //   x    y laius korgus
		Ruut(0.5, 1,70,70,Colors.Red, KuuseNahvtavus);
        Kolmnurk(0.5, 1, 100, 70, Colors.Red,KuuseNahvtavus);
        Ruut(0.5, 0.9, 70, 150, Colors.SaddleBrown, KuuseNahvtavus);
        Kolmnurk(0.5, 0.7,400,160, Colors.DarkGreen,KuuseNahvtavus);
        Kolmnurk(0.5, 0.5, 350, 170, Colors.DarkGreen, KuuseNahvtavus);
        Kolmnurk(0.5, 0.2, 300, 190, Colors.DarkGreen, KuuseNahvtavus);
        //

        // Ehted
        Pall(0.3, 0.7, 20,20,EhteNahtavus, false);
        Pall(0.7, 0.61, 20, 20,EhteNahtavus, false);
        Pall(0.42, 0.52, 20, 20,EhteNahtavus, false);
        Pall(0.54, 0.41, 20, 20,EhteNahtavus, false);
        Pall(0.34, 0.62, 20, 20,EhteNahtavus, false);

        Silt(0.5, 0.09, "⭐", 36, Colors.Gold, false);

        //Tulede loomine 
        LooTuled();


        KuuseKonteiner.Rotation = 90;
        KuuseKonteiner.TranslationX = -10;


        // --------------------- JUHTPANEEL ----------------- //

        //Picker / tegevuse valik
        TegevusPicker = new Picker
        {
            Title = "Vali Tegevus",
            Background = Colors.DarkMagenta,
            TextColor = Colors.White,
            ItemsSource = new List<string> {"Pane püsti", "Ehi", "Süüta tuled", "Vii ära" }
        };

        //Käivitamise nupp 
        KaivitaBtn = new Button
        {



        }; 







        //Grid näitamine
        Content = mainGrid;
        
	}

    
}