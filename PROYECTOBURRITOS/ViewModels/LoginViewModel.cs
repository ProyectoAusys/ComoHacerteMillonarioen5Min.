using System.Windows.Input;
using PROYECTOBURRITOS.Services;
using PROYECTOBURRITOS.Helpers;

namespace PROYECTOBURRITOS.ViewModels
{
    public class LoginViewModel : BindableObject
    {
        private readonly ApiService _api;

        private string _usuario;
        public string Usuario
        {
            get => _usuario;
            set
            {
                _usuario = value;
                OnPropertyChanged();
            }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }

        public LoginViewModel()
        {
            _api = new ApiService();

            LoginCommand = new Command(async () => await LoginAsync());

            GoToRegisterCommand = new Command(async () =>
            {
                await Application.Current.MainPage.Navigation
                    .PushAsync(new registro());
            });
        }

        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Usuario) ||
                string.IsNullOrWhiteSpace(Password))
            {
                await ShowError("Ingrese usuario y contraseña");
                return;
            }

            var result = await _api.LoginAsync(Usuario, Password);

            if (result == null)
            {
                await ShowError("Credenciales incorrectas");
                return;
            }

            SessionManager.SaveSession(result);

            Application.Current.MainPage = new AppShell();

        }

        private Task ShowError(string msg)
        {
            return Application.Current.MainPage
                .DisplayAlert("Error", msg, "OK");
        }
    }
}
