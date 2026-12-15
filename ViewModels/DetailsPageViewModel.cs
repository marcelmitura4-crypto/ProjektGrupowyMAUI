using CommunityToolkit.Mvvm.ComponentModel;

namespace weather_app.ViewModels;

public partial class DetailsPageViewModel : ObservableObject, IQueryAttributable
{
    private const double Norma = 50;

    [ObservableProperty]
    private string _wynik = "";

    [ObservableProperty]
    private string _porownanie = "";

    [ObservableProperty]
    private string _rada = "";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        var pm10 = (double)query["pm10"];
        Wynik = $"PM10: {pm10:0.#} µg/m³";

        if (pm10 > Norma)
        {
            Porownanie = $"Powyżej progu {Norma} µg/m³";
            Rada = "Ogranicz spacery i nie wietrz mieszkania.";
        }
        else
        {
            Porownanie = $"Nie przekracza progu {Norma} µg/m³";
            Rada = "Możesz iść na spacer i wietrzyć mieszkanie.";
        }
    }
}
