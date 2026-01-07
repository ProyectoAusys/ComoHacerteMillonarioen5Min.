using PROYECTOBURRITOS.ViewModels;

namespace PROYECTOBURRITOS;

public partial class registro : ContentPage
{
    public registro()
    {
        InitializeComponent();
        BindingContext = new RegistroViewModel();
    }
}
