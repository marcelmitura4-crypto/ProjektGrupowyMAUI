using System.Text.Json.Serialization;

namespace weather_app.Models;

public record OdpowiedzPowietrze(
    [property: JsonPropertyName("current")] PowietrzeTeraz Teraz);

public record PowietrzeTeraz(
    [property: JsonPropertyName("time")] string? Czas,
    [property: JsonPropertyName("pm10")] double? Pm10,
    [property: JsonPropertyName("pm2_5")] double? Pm25,
    [property: JsonPropertyName("european_aqi")] int? Aqi,
    [property: JsonPropertyName("uv_index")] double? Uv);
