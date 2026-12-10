using weather_app.ViewModels;

namespace weather_app;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _vm;
    private bool _pobrano;

    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (_pobrano)
            return;

        _pobrano = true;
        _vm.OdswiezCommand.Execute(null);
    }
}
