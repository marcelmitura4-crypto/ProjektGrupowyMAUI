using weather_app.ViewModels;

namespace weather_app;

public partial class DetailsPage : ContentPage
{
    public DetailsPage(DetailsPageViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
