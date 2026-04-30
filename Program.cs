using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

public class WeatherResponse
{
    [JsonPropertyName("temperature")]
    public double Temperature { get; set; }

    [JsonPropertyName("windspeed")]
    public double WindSpeed { get; set; }
}

public class WeatherWrapper
{
    [JsonPropertyName("current_weather")]
    public WeatherResponse CurrentWeather { get; set; }
}

class Program
{
    static readonly HttpClient Client = new HttpClient();

    static async Task Main()
    {
        Console.WriteLine("====== Weather Lookup App ======");

        while (true)
        {
            Console.WriteLine("Enter city name (or 'exit' to quit):");
            string city = Console.ReadLine();

            if (city.ToLower() == "exit")
                break;

            Console.WriteLine("Enter latitude:");
            string lat = Console.ReadLine();

            Console.WriteLine("Enter longitude:");
            string lon = Console.ReadLine();

            try
            {
                string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true";

                string json = await Client.GetStringAsync(url);

                WeatherWrapper wrapper = JsonSerializer.Deserialize<WeatherWrapper>(json);

                //conversions: c-> f, kmh -> mph
                // if else if: weather_code -> condition


                Console.WriteLine($"\nCurrent tempurature in {city}: {wrapper.CurrentWeather.Temperature}°C");
                Console.WriteLine($"Wind speed: {wrapper.CurrentWeather.WindSpeed} km/h\n");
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
