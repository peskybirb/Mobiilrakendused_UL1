using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;

namespace M_LOGITge25;

public partial class Kuusk : ContentPage
{
    Random rnd = new Random();

    // layoutid
    public AbsoluteLayout KuuseKonteiner = new AbsoluteLayout
    {
        WidthRequest = 400,
        HeightRequest = 550,
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center
    };
    public VerticalStackLayout juhtpaneel = new VerticalStackLayout
    {
        Padding = 10,
        Spacing = 6
    };
    public HorizontalStackLayout KiirusRida = new HorizontalStackLayout { Spacing = 10 };
    public HorizontalStackLayout AegRida = new HorizontalStackLayout { Spacing = 10 };


    //tekst / täht
    Label taht = null!;

    //kontroll paneel
    Picker TegevusPicker;
    Button KaivitaBtn;
    Label InfoLabel;
    Slider HeledusSlider;
    Stepper KiirusStepper;
    Label KiirusLabel;
    DatePicker KuupaevaPicker;
    TimePicker KellaPicker;

    // listid 
    List<Ellipse> pallid = new List<Ellipse>();
    List<Ellipse> Tuled = new List<Ellipse>();

    // booleanid
    bool KuuskPusti = false;
    bool KuusEhitud = false;
    bool TuledPolevad = false;
    bool KuuseNahvtavus = true;
    bool EhteNahtavus = false;

    /// <summary>
    /// Main progrm , ehitab kuuse ja sellele lisa elemendid
    /// </summary>
    public Kuusk()
    {
        Grid mainGrid = new Grid
        {
            BackgroundColor = Colors.LightPink,
            RowDefinitions =
            {
            new RowDefinition {Height = GridLength.Star },
            new RowDefinition {Height = GridLength.Auto }
            }
        };

        // kuusk 
        //   x    y laius korgus
        Ruut(0.5, 1, 70, 70, Colors.Red, KuuseNahvtavus);
        Kolmnurk(0.5, 1, 100, 70, Colors.Red, KuuseNahvtavus);
        Ruut(0.5, 0.9, 70, 150, Colors.SaddleBrown, KuuseNahvtavus);
        Kolmnurk(0.5, 0.7, 400, 160, Colors.DarkGreen, KuuseNahvtavus);
        Kolmnurk(0.5, 0.5, 350, 170, Colors.DarkGreen, KuuseNahvtavus);
        Kolmnurk(0.5, 0.2, 300, 190, Colors.DarkGreen, KuuseNahvtavus);
        //

        // Ehted
        Pall(0.3, 0.7, 20, 20, EhteNahtavus, false);
        Pall(0.7, 0.61, 20, 20, EhteNahtavus, false);
        Pall(0.42, 0.52, 20, 20, EhteNahtavus, false);
        Pall(0.54, 0.41, 20, 20, EhteNahtavus, false);
        Pall(0.34, 0.62, 20, 20, EhteNahtavus, false);
        //

        Silt(0.5, 0.09, "⭐", 36, Colors.Gold, false);

        //Tulede loomine 
        LooTuled();

        KuuseKonteiner.Rotation = 90;
        KuuseKonteiner.TranslationX = -150;


        // --------------------- JUHTPANEEL ----------------- //

        //Picker / tegevuse valik
        TegevusPicker = new Picker
        {
            Title = "Vali Tegevus",
            TextColor = Colors.PowderBlue,
            Background = Colors.DarkMagenta,
            ItemsSource = new List<string> { "Pane püsti", "Ehi", "Süüta tuled", "Vii ära" }
        };
        juhtpaneel.Add(TegevusPicker);
        //

        //Käivitamise nupp 
        KaivitaBtn = new Button
        {
            Text = "Käivita",
            BackgroundColor = Colors.DarkMagenta,
            TextColor = Colors.PowderBlue
        };
        KaivitaBtn.Clicked += OnActionClicked;
        juhtpaneel.Add(KaivitaBtn);


        //tekst 
        InfoLabel = new Label
        {
            Text = "",
            TextColor = Colors.PowderBlue,
            FontAttributes = FontAttributes.Bold,
            HorizontalTextAlignment = TextAlignment.Center
        };
        juhtpaneel.Add(InfoLabel);
        //

        // slider heleduse seadmiseks
        HeledusSlider = new Slider
        {
            Minimum = 0.0,
            Maximum = 1.0,
            Value = 1.0
        };
        juhtpaneel.Add(HeledusSlider);
        //

        // animatsiooni kiiruse stepper
        KiirusStepper = new Stepper
        {
            BackgroundColor = Colors.DarkMagenta,
            Maximum = 2000,
            Minimum = 500,
            Increment = 100,
            Value = 1000,
        };

        //Kiiruse stepperi kiri
        KiirusLabel = new Label
        {
            TextColor = Colors.PowderBlue,
            Text = "Kiirus: 1000 ms",
            BackgroundColor = Colors.DarkMagenta,
            VerticalOptions = LayoutOptions.Center
        };
        KiirusStepper.ValueChanged += (s, e) => KiirusLabel.Text = $"Kiirus: {KiirusStepper.Value} ms";

        KiirusRida.Add(KiirusStepper);
        KiirusRida.Add(KiirusLabel);
        juhtpaneel.Add(KiirusRida);
        //

        //Kuupäeva valik
        KuupaevaPicker = new DatePicker
        {
            TextColor = Colors.PowderBlue,
            Date = DateTime.Today,
            BackgroundColor = Colors.DarkMagenta
        };

        //Kella valik
        KellaPicker = new TimePicker
        {
            TextColor = Colors.PowderBlue,
            Time = new TimeSpan(18, 0, 0),
            BackgroundColor = Colors.DarkMagenta
        };

        AegRida.Add(KuupaevaPicker);
        AegRida.Add(KellaPicker);
        juhtpaneel.Add(AegRida);
        //


        mainGrid.Add(KuuseKonteiner, 0, 0);
        mainGrid.Add(juhtpaneel, 0, 1);

        //Grid näitamine
        Content = mainGrid;

    }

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
    public void Kolmnurk(double x, double y, double laius, double korgus, Color varv, bool Nahtavus)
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
    public void Pall(double x, double y, double laius, double korgus, bool nahtavus, bool OnTuli)
    {
        int r = rnd.Next(256);
        int g = rnd.Next(256);
        int b = rnd.Next(256);

        Ellipse pall = new Ellipse
        {
            WidthRequest = laius,
            HeightRequest = korgus,
            Fill = new SolidColorBrush(Color.FromRgb(r, g, b)),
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
    public void Silt(double x, double y, string tekst, double suurus, Color varv, bool nahtavus)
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
    public async Task JouluTuled(int Kiirus)
    {
        foreach (Ellipse tuli in Tuled)
        {
            if (!TuledPolevad) break;

            tuli.Fill = Colors.Yellow;
        }

        while (TuledPolevad)
        {
            int paus = (int)(KiirusStepper.Value / 8);

            foreach (Ellipse tuli in Tuled)
            {
                tuli.Opacity = 0.2;
                await Task.Delay(paus);
                tuli.Opacity = HeledusSlider.Value;
                await Task.Delay(paus);
            }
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

        foreach (Ellipse tuli in Tuled)
        {
            tuli.Fill = Colors.Gray;
        };
        

    }

    public async void OnActionClicked(object? sender, EventArgs e)
    {
        string? tegevus = TegevusPicker.SelectedItem as string;
        if (tegevus == null)
        {
            InfoLabel.Text = "Vali enne tegevus!";
            return;
        }

        int kiirus = (int)KiirusStepper.Value;   // animatsiooni kiirus ms
        DateTime kp = KuupaevaPicker.Date ?? DateTime.Today;
        TimeSpan kell = KellaPicker.Time ?? TimeSpan.Zero;

        switch (tegevus)
        {
            case "Pane püsti":
                await PanePusti(kp);
                break;
            case "Ehi":
                await Ehi();
                break;
            case "Süüta tuled":
                await SuutaTuled(kell, kiirus);
                break;
            case "Vii ära":
                await ViiAra(kp);
                break;
        }
    }

    private async Task SuutaTuled(TimeSpan kell, int kiirus)
    {
        if (!KuuskPusti)
        {
            InfoLabel.Text = "Enne tuled süütamist pane kuusk püsti!";
            return;
        }

        if (kell.Hours < 16)
        {
            InfoLabel.Text = "Päeval tuleseid ei süüdata";
            return;
        }

        TuledPolevad = true;
        InfoLabel.Text = "Tulede süttivad";
        await JouluTuled(kiirus);
        InfoLabel.Text = "Tuled põlevad";
    }

    private async Task Ehi()
    {
        // kas kuus on püsti
        if (!KuuskPusti)
        {
            InfoLabel.Text = "Enne ehtimist pane kuusk püsti!";
            return;
        }

        // kas kuus on ehitud
        if (KuusEhitud)
        {
            InfoLabel.Text = "Kuusk on juba ehitud!";
            return;
        }
        
        // paneme ehted peale
        foreach (Ellipse pall in pallid)
        {
            pall.IsVisible = true;
            await Task.Delay(100);
        }
        // näitame tähte
        taht.IsVisible = true;

        // paneme tuled peale
        foreach (Ellipse tuli in Tuled) 
        {
            tuli.IsVisible = true;
            await Task.Delay(100);
        
        };

        KuusEhitud = true;
        InfoLabel.Text = "Kuusk on ehitud!";
    }

    private async Task PanePusti(DateTime kp)
    {
        //kontrollib kuupäeva
        if (kp.Month != 12)
        {
            InfoLabel.Text = "Kuusk tuuakse tuppa alles detsembris!";
            return;
        }
        //kontrollib kas kuusk on juba püsti
        if (KuuskPusti)
        {
            InfoLabel.Text = "Kuusk on juba püsti!";
            return;
        }

        //toome kuuse keskele
        for (int i = 0; i < 75; i++)
        {
            KuuseKonteiner.TranslationX += 2;
            await Task.Delay(1);
        };

        //keerame kuuse püsti
        for (int k = 0; k < 45; k++)
        {
            KuuseKonteiner.Rotation -= 2;
            await Task.Delay(1);
        };



        KuuskPusti = true;
        InfoLabel.Text = "Kuusk on püsti!";
    }

    private async Task ViiAra(DateTime kp)
    {
        //kas kuusk on püsti ? 
        if (!KuuskPusti)
        {
            InfoLabel.Text = "Enne viimist pane kuusk püsti olema";
            return;
        }

        bool lubatud = (kp.Month == 1 && kp.Day >= 6) || kp.Month == 2;

        //kas on õige aeg ? 
        if (!lubatud)
        {
            InfoLabel.Text = "Kuusk jääb tuppa kolmekoningapäevani";
            return;
        }

        TuledPolevad = false;

        //pallid kaovad ükshaaval
        foreach (Ellipse pall in pallid)
        {
            pall.IsVisible = false;
            await Task.Delay(100);
        }
        taht.IsVisible = false;

        // tuled kustuvad ükshaaval
        foreach (Ellipse tuli in Tuled)
        {
            tuli.Fill = Colors.Gray;
            tuli.Opacity = 1.0;
        }

        // tuled kaovad ükshaaval
        foreach (Ellipse tuli in Tuled)
        {
            tuli.IsVisible = false;
            await Task.Delay(100);
        }

        //paneme kuuse külili jälle
        for (int i = 0; i < 45; i++)
        {
            KuuseKonteiner.Rotation += 2;
            await Task.Delay(1);
        }

        //liigutame kuuse eest öra / tagasi algusesse
        for (int k = 0; k < 75; k++)
        {
            KuuseKonteiner.TranslationX -= 2;
            await Task.Delay(1);
        }

        KuuskPusti = false;
        TuledPolevad = false;
        KuusEhitud = false;
    }
}