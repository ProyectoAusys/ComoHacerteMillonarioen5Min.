using PROYECTOBURRITOS.ViewModels;

namespace PROYECTOBURRITOS.Views;

public partial class GastosFijosPage : ContentPage
{
    public GastosFijosPage()
    {
        InitializeComponent();
        BindingContext = new GastosFijosViewModel();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is GastosFijosViewModel vm)
            vm.Inicializar();
    }
}

