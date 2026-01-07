using PROYECTOBURRITOS.ViewModels;

namespace PROYECTOBURRITOS.Views;

public partial class ConfiguracionPage : ContentPage
{
    public ConfiguracionPage()
    {
        InitializeComponent();
        BindingContext = new ConfiguracionViewModel();
    }
}
