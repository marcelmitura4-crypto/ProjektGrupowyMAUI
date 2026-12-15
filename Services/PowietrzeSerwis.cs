using System.Net.Http.Json;
using weather_app.Models;

namespace weather_app.Services;

public class PowietrzeSerwis
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://air-quality-api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    public Task<OdpowiedzPowietrze?> PobierzAsync() =>
        _http.GetFromJsonAsync<OdpowiedzPowietrze>(
            "v1/air-quality?latitude=50.06&longitude=19.94&current=pm10,pm2_5,european_aqi,uv_index&timezone=Europe/Warsaw&domains=cams_global");
}
