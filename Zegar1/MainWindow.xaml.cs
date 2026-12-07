using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Zegar;

namespace Zegar1
{
    public partial class MainWindow : Window
    {
        DispatcherTimer timer = new DispatcherTimer();
        OpenMeteoService serwis = new OpenMeteoService();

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

        // Przycisk Szukaj
        private async void SzukajButton_Click(object sender, RoutedEventArgs e)
        {
            await Szukaj();
        }

        // DODATKOWE ZADANIE: Skrot (Enter w polu tekstowym)
        private async void MiastoBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                await Szukaj();
            }
        }

        private async Task Szukaj()
        {
            WyczyscWynik();
            MiastaList.ItemsSource = null;

            string nazwa = MiastoBox.Text.Trim();

            if (nazwa == "")
            {
                OpisText.Text = "Wpisz nazwę miasta";
                return;
            }

            try
            {
                List<Miejscowosc> lista = await serwis.SzukajMiast(nazwa);

                if (lista.Count == 0)
                {
                    OpisText.Text = "Nie znaleziono miasta";
                }
                else
                {
                    MiastaList.ItemsSource = lista;
                }
            }
            catch (Exception)
            {
                OpisText.Text = "Nie udało się pobrać pogody";
            }
        }

        // Wybor miejscowosci z listy
        private async void MiastaList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Miejscowosc wybrana = MiastaList.SelectedItem as Miejscowosc;

            if (wybrana == null)
            {
                return;
            }

            await PokazPogode(wybrana);
        }

        private async Task PokazPogode(Miejscowosc miejscowosc)
        {
            WyczyscWynik();
            StatusText.Text = "Pobieram...";

            try
            {
                Pogoda pogoda = await serwis.PobierzPogode(miejscowosc.Szerokosc, miejscowosc.Dlugosc);
                CultureInfo pl = new CultureInfo("pl-PL");

                MiastoText.Text = miejscowosc.Nazwa;
                TemperaturaText.Text = "Temperatura: " + pogoda.Temperatura.ToString("0.0", pl) + " °C";
                OdczuwalnaText.Text = "Odczuwalna: " + pogoda.Odczuwalna.ToString("0.0", pl) + " °C";
                WiatrText.Text = "Wiatr: " + pogoda.Wiatr.ToString("0.0", pl) + " km/h";
                OpisText.Text = "Pogoda: " + OpisPogody(pogoda.Kod);

                if (pogoda.Temperatura < 0)
                {
                    WynikPanel.Background = Brushes.RoyalBlue;
                }
                else if (pogoda.Temperatura > 25)
                {
                    WynikPanel.Background = Brushes.DarkOrange;
                }

                StatusText.Text = "Pobrano o " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception)
            {
                WyczyscWynik();
                OpisText.Text = "Nie udało się pobrać pogody";
            }
        }

        private void WyczyscWynik()
        {
            MiastoText.Text = "";
            TemperaturaText.Text = "";
            OdczuwalnaText.Text = "";
            WiatrText.Text = "";
            OpisText.Text = "";
            StatusText.Text = "";
            WynikPanel.Background = Brushes.Transparent;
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