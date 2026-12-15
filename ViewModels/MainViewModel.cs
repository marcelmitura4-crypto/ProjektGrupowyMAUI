using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using weather_app.Services;

namespace weather_app.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly PowietrzeSerwis _serwis;
    private double? _pomiarPm10;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string _aktualizacja = "";

    [ObservableProperty]
    private string _komunikat = "";

    [ObservableProperty]
    private string _pm10 = "-";

    [ObservableProperty]
    private string _pm25 = "-";

    [ObservableProperty]
    private string _aqi = "-";

    [ObservableProperty]
    private string _uv = "-";

    public MainViewModel(PowietrzeSerwis serwis)
    {
        _serwis = serwis;
    }

    [RelayCommand(CanExecute = nameof(MoznaPobrac))]
    private async Task Odswiez()
    {
        Komunikat = "";

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            Komunikat = "Brak internetu. Sprawdź połączenie i spróbuj ponownie.";
            return;
        }

        IsBusy = true;
        try
        {
            var dane = await _serwis.PobierzAsync();
            if (dane == null)
            {
                Komunikat = "Serwer nie zwrócił danych.";
                return;
            }

            var teraz = dane.Teraz;
            _pomiarPm10 = teraz.Pm10;
            Pm10 = Tekst(teraz.Pm10, "µg/m³");
            Pm25 = Tekst(teraz.Pm25, "µg/m³");
            Aqi = Tekst(teraz.Aqi, "");
            Uv = Tekst(teraz.Uv, "");
            Aktualizacja = "Dane z: " + teraz.Czas?.Replace("T", " ");
        }
        catch (HttpRequestException)
        {
            Komunikat = "Nie udało się połączyć z serwerem. Spróbuj później.";
        }
        catch (TaskCanceledException)
        {
            Komunikat = "Serwer za długo nie odpowiada. Spróbuj jeszcze raz.";
        }
        catch (JsonException)
        {
            Komunikat = "Serwer odesłał dane w złym formacie.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CoToZnaczy()
    {
        if (_pomiarPm10 == null)
        {
            Komunikat = "Najpierw pobierz dane.";
            return;
        }

        await Shell.Current.GoToAsync("details", new Dictionary<string, object>
        {
            ["pm10"] = _pomiarPm10.Value
        });
    }

    private bool MoznaPobrac()
    {
        return !IsBusy;
    }

    private static string Tekst(double? wartosc, string jednostka)
    {
        if (wartosc == null)
            return "brak danych";
        return $"{wartosc:0.#} {jednostka}".Trim();
    }
}
