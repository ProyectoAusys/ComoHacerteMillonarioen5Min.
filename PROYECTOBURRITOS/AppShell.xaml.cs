using PROYECTOBURRITOS. Helpers;
using Microsoft.Maui.Storage;
using PROYECTOBURRITOS.Views;

namespace PROYECTOBURRITOS;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        BindingContext = new
        {
            UsuarioNombre = SessionManager.GetUsuarioNombre() ?? "Usuario"
        };


        Routing.RegisterRoute("LoginPage", typeof(MainPage));
        Routing.RegisterRoute("NuevoGastoPage", typeof(NuevoGastoPage));
        Routing.RegisterRoute("NuevoIngresoPage", typeof(NuevoIngresoPage));
        Routing.RegisterRoute("GastosFijosPage", typeof(GastosFijosPage));
    }

    private void OnLogoutClicked(object sender, EventArgs e)
    {
        SessionManager.Logout();

        if (Application.Current != null)
        {
            Application.Current.MainPage = new NavigationPage(new MainPage());
        }
    }

}
