using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using System.Text.Json;
using System.Windows.Media;

namespace Zegar1
{
    public partial class MainWindow : Window
    {
        DispatcherTimer timer = new DispatcherTimer();
        HttpClient klient = new HttpClient();

        public MainWindow()
        {
            InitializeComponent();

            Odswiez();

            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            Odswiez();
        }

        private void Odswiez()
        {
            DateTime teraz = DateTime.Now;
            CultureInfo pl = new CultureInfo("pl-PL");

            GodzinaText.Text = teraz.ToString("HH:mm:ss");
            DataText.Text = teraz.ToString("dddd, d MMMM yyyy", pl);

            TydzienText.Text = "Numer tygodnia: " +
                ISOWeek.GetWeekOfYear(teraz);

        }

        private async void WarszawaButton_Click(object sender, RoutedEventArgs e)
        {
            string adres = "https://api.open-meteo.com/v1/forecast?latitude=52.23&longitude=21.01&current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code,apparent_temperature";
            await PobierzPogode(adres, "Warszawa");
        }

        private async void GdanskButton_Click(object sender, RoutedEventArgs e)
        {
            string adres = "https://api.open-meteo.com/v1/forecast?latitude=54.35&longitude=18.65&current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code,apparent_temperature";
            await PobierzPogode(adres, "Gdansk");
        }
        private async Task PobierzPogode(string adres, string miasto)
        {
            MiastoText.Text = "";
            TemperaturaText.Text = "";
            WiatrText.Text = "";
            OpisText.Text = "";
            StatusText.Text = "Pobieram...";
            OdczuwalnaText.Text = "";
            WynikPanel.Background = Brushes.Transparent;

            try
            {
                string json = await klient.GetStringAsync(adres);
                CultureInfo pl = new CultureInfo("pl-PL");

                using (JsonDocument dokument = JsonDocument.Parse(json)) {

                    JsonElement current = dokument.RootElement.GetProperty("current");

                    double temperatura = current.GetProperty("temperature_2m").GetDouble();
                    double wiatr = current.GetProperty("wind_speed_10m").GetDouble();
                    int kod = current.GetProperty("weather_code").GetInt32();
                    double odczuwalna = current.GetProperty("apparent_temperature").GetDouble();

                    MiastoText.Text = miasto;
                    TemperaturaText.Text = "Temperatura: " + temperatura.ToString("0.0", pl) + "C";
                     WiatrText.Text = "Wiatr: " + wiatr.ToString("0.0", pl) + "km/h";
                    OpisText.Text = "Pogoda: " + OpisPogody(kod);
                    OdczuwalnaText.Text = "Odczuwalna: " + odczuwalna.ToString("0.0", pl) + " °C";

                    if (temperatura < 0)
                    {
                        WynikPanel.Background = Brushes.RoyalBlue;
                    }
                    else if (temperatura > 25)
                    {
                        WynikPanel.Background = Brushes.DarkOrange;
                    }
                    else
                    {
                        WynikPanel.Background = Brushes.Transparent;
                    }

                }

                StatusText.Text = "Pobrano o " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                MiastoText.Text = "";
                TemperaturaText.Text = "";
                WiatrText.Text = "";
                OpisText.Text = "Nie udało się pobrać pogody";
                StatusText.Text = "";
                OdczuwalnaText.Text = "";
                WynikPanel.Background = Brushes.Transparent;
            }
        }
        private string OpisPogody(int kod)
        {
            if (kod == 0)
            {
                return "bezchmurnie";
            }
            else if (kod >= 1 && kod <= 3)
            {
                return "zachmurzenie";
            }
            else if (kod == 45 || kod == 48)
            {
                return "mgła";
            }
            else if (kod >= 61 && kod <= 65)
            {
                return "deszcz";
            }
            else if (kod >= 71 && kod <= 75)
            {
                return "śnieg";
            }
            else if (kod == 95)
            {
                return "burza";
            }
            else
            {
                return "nieznana pogoda";
            }
        }
    }
}