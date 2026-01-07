using System.Text.RegularExpressions;
using System.Windows.Input;
using PROYECTOBURRITOS.Services;
using PROYECTOBURRITOS.Views;
using PROYECTOBURRITOS.Helpers;
using Microsoft.Maui.Storage;

namespace PROYECTOBURRITOS.ViewModels
{
    public class RegistroViewModel : BindableObject
    {
        private readonly ApiService _api;

        private string _usuario;
        public string Usuario
        {
            get => _usuario;
            set { _usuario = value; OnPropertyChanged(); }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TieneLongitud));
                OnPropertyChanged(nameof(TieneMinuscula));
                OnPropertyChanged(nameof(TieneNumero));
                OnPropertyChanged(nameof(TieneEspecial));
            }
        }

        private string _confirmPassword;
        public string ConfirmPassword
        {
            get => _confirmPassword;
            set { _confirmPassword = value; OnPropertyChanged(); }
        }

        private string _salario;
        public string Salario
        {
            get => _salario;
            set { _salario = value; OnPropertyChanged(); }
        }

        public bool TieneLongitud => !string.IsNullOrEmpty(Password) && Password.Length <= 8;
        public bool TieneMinuscula => Regex.IsMatch(Password ?? "", "[a-z]");
        public bool TieneNumero => Regex.IsMatch(Password ?? "", "[0-9]");
        public bool TieneEspecial => Regex.IsMatch(Password ?? "", @"[^a-zA-Z0-9]");

        public ICommand RegistrarCommand { get; }
        public ICommand RegresarLoginCommand { get; }

        public RegistroViewModel()
        {
            _api = new ApiService();

            RegistrarCommand = new Command(async () => await Registrar());
            RegresarLoginCommand = new Command(async () =>
                await Application.Current.MainPage.Navigation.PopAsync());
        }

        private async Task Registrar()
        {
            if (string.IsNullOrWhiteSpace(Usuario) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(ConfirmPassword) ||
                string.IsNullOrWhiteSpace(Salario))
            {
                await Alert("Completa todos los campos");
                return;
            }

            if (Password != ConfirmPassword)
            {
                await Alert("Las contraseñas no coinciden");
                return;
            }

            if (!(TieneLongitud && TieneMinuscula && TieneNumero && TieneEspecial))
            {
                await Alert("La contraseña no cumple los requisitos");
                return;
            }

            if (!decimal.TryParse(Salario, out var salario) || salario < 0)
            {
                await Alert("Salario inválido");
                return;
            }

            var result = await _api.Register(Usuario, Password, salario);

            if (result == null)
            {
                await Alert("No se pudo registrar (usuario ya existe o error del servidor)");
                return;
            }

            SessionManager.SaveSession(result);

            Preferences.Set("GastosFijosCompletos", false);

            Application.Current.MainPage = new NavigationPage(new GastosFijosPage());
        }

        private Task Alert(string msg) =>
            Application.Current.MainPage.DisplayAlert("Error", msg, "OK");
    }
}
