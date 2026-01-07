using PROYECTOBURRITOS.ViewModels;

namespace PROYECTOBURRITOS;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new LoginViewModel();
    }
}
