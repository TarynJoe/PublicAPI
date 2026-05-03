using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

public class WeatherResponse
{
    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("apparent_temperature")]
    public double FeelsLike { get; set; }

    [JsonPropertyName("relative_humidity_2m")]
    public double Humidity { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; set; }
    
    [JsonPropertyName("weather_code")]
    public double WeatherCode { get; set; }
}

public class WeatherWrapper
{
    [JsonPropertyName("current")]
    public WeatherResponse Current { get; set; }
}

class Program
{
    static readonly HttpClient Client = new HttpClient();

    static async Task Main()
    {
        Console.WriteLine("GLOBAL WEATHER OBSERVER");

        while (true)
        {
            Console.Write("\nEnter City Name (or 'exit'): ");
            string city = Console.ReadLine();

            if (city.ToLower() == "exit")
                break;

            Console.Write("Enter Latitude and Longitude (e.g., 40.71 -74.01): ");
            string latlon = Console.ReadLine();
            string[] parts = latlon.Split(' ');
            string lat = parts[0];
            string lon = parts[1];

            try
            {
                string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,weather_code";

                string json = await Client.GetStringAsync(url);

                WeatherWrapper wrapper = JsonSerializer.Deserialize<WeatherWrapper>(json);

                //conversions: c-> f, kmh -> mph

                double tempF = (wrapper.Current.Temperature * 1.8) + 32;
                double feelsLikeF = (wrapper.Current.FeelsLike * 1.8) + 32;
                double windMph = wrapper.Current.WindSpeed * 0.621371;

                // if else if: weather_code -> condition
                string condition;
                if (wrapper.Current.WeatherCode == 0)
                {
                    condition = "Clear sky";
                }
                else if (wrapper.Current.WeatherCode >= 1 && wrapper.Current.WeatherCode <= 3)
                {
                    condition = "Partly Cloudy";
                }
                else if (wrapper.Current.WeatherCode >= 61 && wrapper.Current.WeatherCode <= 65)
                {
                    condition = "Rainy";
                }
                else if (wrapper.Current.WeatherCode >= 71 && wrapper.Current.WeatherCode <= 75)
                {
                    condition = "Snowy";

                }
                else
                {
                    condition = "Cloudy";
                }
                Console.WriteLine($"--- Report for {city.ToUpper()} ---");
                Console.WriteLine($"Condition:   {condition}");
                Console.WriteLine($"Actual Temp: {wrapper.Current.Temperature} °C / {tempF:F1} °F");
                Console.WriteLine($"Feels Like:  {wrapper.Current.FeelsLike} °C / {feelsLikeF:F1} °F");
                Console.WriteLine($"Humidity:    {wrapper.Current.Humidity}%");
                Console.WriteLine($"Wind speed:  {wrapper.Current.WindSpeed} km/h / {windMph:F1} mph");
                Console.WriteLine("-------------------------------");
                // ....more
            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        Console.WriteLine("You have read data automatically from public API");
    }
}
