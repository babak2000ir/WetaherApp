using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace WetaherApp
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        private async void RefreshWeatherButton_Clicked(object sender, EventArgs e)
        {
            WeatherService.Location = City.Text;
            await WeatherService.Refresh();
            var weather = WeatherService.weather;

            LocationName.Text = $"{weather.Location.Name}, {weather.Location.Region}";
            LocalTime.Text = weather.Location.Localtime;

            ConditionText.Text = weather.Current.Condition.Text;
            Temperature.Text = $"{weather.Current.TempC} °C";
            FeelsLike.Text = $"Feels like {weather.Current.FeelsLikeC} °C";

            WindSpeed.Text = $"{weather.Current.WindKph} kph";
            WindDirection.Text = weather.Current.WindDir;

            Humidity.Text = $"{weather.Current.Humidity}%";
            Pressure.Text = $"{weather.Current.PressureMb} mb";
            Visibility.Text = $"{weather.Current.VisibilityKm} km";

            UVIndex.Text = weather.Current.UV.ToString();
            Cloud.Text = $"{weather.Current.Cloud}%";
            DewPoint.Text = $"{weather.Current.DewPointC} °C";
            Gust.Text = $"{weather.Current.GustKph} kph";

            WeatherIcon.Source = "https:" + weather.Current.Condition.Icon;
        }
    }

    public class WeatherService
    {
        public static string? Location { get; set; }
        private static WeatherResponse? _weather;
        public static WeatherResponse weather
        {
            get { return _weather; }
        }

        public static async Task Refresh()
        {
            using HttpClient client = new HttpClient();
            var url = $"https://api.weatherapi.com/v1/current.json?q={Location}&aqi=no&pollen=no&lang=string&current_fields=string&key=f38cabd54b124ed1851131617260405";
            var response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                _weather = JsonSerializer.Deserialize<WeatherResponse>(content);
            }
        }
    }

    public class WeatherResponse
    {
        [JsonPropertyName("location")]
        public Location? Location { get; set; }

        [JsonPropertyName("current")]
        public Current? Current { get; set; }
    }

    public class Location
    {
        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("region")]
        public string? Region { get; set; }

        [JsonPropertyName("country")]
        public string? Country { get; set; }

        [JsonPropertyName("lat")]
        public double Lat { get; set; }

        [JsonPropertyName("lon")]
        public double Lon { get; set; }

        [JsonPropertyName("tz_id")]
        public string? TimeZoneId { get; set; }

        [JsonPropertyName("localtime_epoch")]
        public long LocaltimeEpoch { get; set; }

        [JsonPropertyName("localtime")]
        public string? Localtime { get; set; }
    }

    public class Current
    {
        [JsonPropertyName("last_updated_epoch")]
        public long LastUpdatedEpoch { get; set; }

        [JsonPropertyName("last_updated")]
        public string? LastUpdated { get; set; }

        [JsonPropertyName("temp_c")]
        public double TempC { get; set; }

        [JsonPropertyName("temp_f")]
        public double TempF { get; set; }

        [JsonPropertyName("is_day")]
        public int IsDay { get; set; }

        [JsonPropertyName("condition")]
        public Condition? Condition { get; set; }

        [JsonPropertyName("wind_mph")]
        public double WindMph { get; set; }

        [JsonPropertyName("wind_kph")]
        public double WindKph { get; set; }

        [JsonPropertyName("wind_degree")]
        public int WindDegree { get; set; }

        [JsonPropertyName("wind_dir")]
        public string? WindDir { get; set; }

        [JsonPropertyName("pressure_mb")]
        public double PressureMb { get; set; }

        [JsonPropertyName("pressure_in")]
        public double PressureIn { get; set; }

        [JsonPropertyName("precip_mm")]
        public double PrecipMm { get; set; }

        [JsonPropertyName("precip_in")]
        public double PrecipIn { get; set; }

        [JsonPropertyName("humidity")]
        public int Humidity { get; set; }

        [JsonPropertyName("cloud")]
        public int Cloud { get; set; }

        [JsonPropertyName("feelslike_c")]
        public double FeelsLikeC { get; set; }

        [JsonPropertyName("feelslike_f")]
        public double FeelsLikeF { get; set; }

        [JsonPropertyName("windchill_c")]
        public double WindChillC { get; set; }

        [JsonPropertyName("windchill_f")]
        public double WindChillF { get; set; }

        [JsonPropertyName("heatindex_c")]
        public double HeatIndexC { get; set; }

        [JsonPropertyName("heatindex_f")]
        public double HeatIndexF { get; set; }

        [JsonPropertyName("dewpoint_c")]
        public double DewPointC { get; set; }

        [JsonPropertyName("dewpoint_f")]
        public double DewPointF { get; set; }

        [JsonPropertyName("vis_km")]
        public double VisibilityKm { get; set; }

        [JsonPropertyName("vis_miles")]
        public double VisibilityMiles { get; set; }

        [JsonPropertyName("uv")]
        public double UV { get; set; }

        [JsonPropertyName("gust_mph")]
        public double GustMph { get; set; }

        [JsonPropertyName("gust_kph")]
        public double GustKph { get; set; }

        [JsonPropertyName("short_rad")]
        public double ShortRad { get; set; }

        [JsonPropertyName("diff_rad")]
        public double DiffRad { get; set; }

        [JsonPropertyName("dni")]
        public double DNI { get; set; }

        [JsonPropertyName("gti")]
        public double GTI { get; set; }
    }

    public class Condition
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }

        [JsonPropertyName("icon")]
        public string? Icon { get; set; }

        [JsonPropertyName("code")]
        public int Code { get; set; }
    }
}
