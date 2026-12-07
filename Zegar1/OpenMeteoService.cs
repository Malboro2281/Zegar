using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Zegar
{
    // Jedna znaleziona miejscowosc
    public class Miejscowosc
    {
        public string Nazwa { get; set; }
        public string Region { get; set; }
        public string Kraj { get; set; }
        public double Szerokosc { get; set; }
        public double Dlugosc { get; set; }

        // tak miejscowosc wyglada w ListBoxie
        public override string ToString()
        {
            if (Region == "")
            {
                return Nazwa + ", " + Kraj;
            }
            return Nazwa + ", " + Region + ", " + Kraj;
        }
    }

    // Dane pogodowe
    public class Pogoda
    {
        public double Temperatura { get; set; }
        public double Odczuwalna { get; set; }
        public double Wiatr { get; set; }
        public int Kod { get; set; }
    }

    // Cala komunikacja z Openmeteo
    public class OpenMeteoService
    {
        // HttpClient tworzony raz na cala aplikacje
        private static readonly HttpClient klient = new HttpClient();

        public async Task<List<Miejscowosc>> SzukajMiast(string nazwa)
        {
            string adres = "https://geocoding-api.open-meteo.com/v1/search?name=" +
                           Uri.EscapeDataString(nazwa) +
                           "&language=pl&count=5";

            string json = await klient.GetStringAsync(adres);

            List<Miejscowosc> lista = new List<Miejscowosc>();

            using (JsonDocument dokument = JsonDocument.Parse(json))
            {
                JsonElement wyniki;

                // gdy nic nie znaleziono w JSON nie ma pola results
                if (dokument.RootElement.TryGetProperty("results", out wyniki))
                {
                    foreach (JsonElement w in wyniki.EnumerateArray())
                    {
                        Miejscowosc m = new Miejscowosc();
                        m.Nazwa = w.GetProperty("name").GetString();
                        m.Szerokosc = w.GetProperty("latitude").GetDouble();
                        m.Dlugosc = w.GetProperty("longitude").GetDouble();

                        m.Region = "";
                        JsonElement region;
                        if (w.TryGetProperty("admin1", out region))
                        {
                            m.Region = region.GetString();
                        }

                        m.Kraj = "";
                        JsonElement kraj;
                        if (w.TryGetProperty("country", out kraj))
                        {
                            m.Kraj = kraj.GetString();
                        }

                        lista.Add(m);
                    }
                }
            }

            return lista;
        }

        public async Task<Pogoda> PobierzPogode(double szerokosc, double dlugosc)
        {
            // InvariantCultur zeby w adresie byla kropka a nie przecinek
            string adres = "https://api.open-meteo.com/v1/forecast?latitude=" +
                           szerokosc.ToString(CultureInfo.InvariantCulture) +
                           "&longitude=" +
                           dlugosc.ToString(CultureInfo.InvariantCulture) +
                           "&current=temperature_2m,wind_speed_10m,weather_code,apparent_temperature";

            string json = await klient.GetStringAsync(adres);

            Pogoda pogoda = new Pogoda();

            using (JsonDocument dokument = JsonDocument.Parse(json))
            {
                JsonElement current = dokument.RootElement.GetProperty("current");

                pogoda.Temperatura = current.GetProperty("temperature_2m").GetDouble();
                pogoda.Wiatr = current.GetProperty("wind_speed_10m").GetDouble();
                pogoda.Kod = current.GetProperty("weather_code").GetInt32();
                pogoda.Odczuwalna = current.GetProperty("apparent_temperature").GetDouble();
            }

            return pogoda;
        }
    }
}