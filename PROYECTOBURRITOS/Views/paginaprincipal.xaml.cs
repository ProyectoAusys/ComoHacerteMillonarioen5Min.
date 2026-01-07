using PROYECTOBURRITOS.ViewModels;

namespace PROYECTOBURRITOS;

public partial class paginaprincipal : ContentPage
{
    private readonly PrincipalViewModel _vm;

    public paginaprincipal()
    {
        InitializeComponent();
        _vm = new PrincipalViewModel();
        BindingContext = _vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CargarDatos();
    }
}
