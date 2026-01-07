using PROYECTOBURRITOS.Helpers;
using PROYECTOBURRITOS.Services;
using System.Globalization;
using System.Windows.Input;

namespace PROYECTOBURRITOS.ViewModels
{
    public class ConfiguracionViewModel : BindableObject
    {
        private readonly ApiService _api;

        // ======================
        // USUARIO
        // ======================
        public string NombreUsuario { get; }

        // ======================
        // SALDO FIJO
        // ======================
        private string _saldoFijo;
        public string SaldoFijo
        {
            get => _saldoFijo;
            set
            {
                _saldoFijo = value;
                OnPropertyChanged();
            }
        }

        // ======================
        // PASSWORD
        // ======================
        private string _nuevaPassword;
        public string NuevaPassword
        {
            get => _nuevaPassword;
            set
            {
                _nuevaPassword = value;
                OnPropertyChanged();
            }
        }

        private string _confirmarPassword;
        public string ConfirmarPassword
        {
            get => _confirmarPassword;
            set
            {
                _confirmarPassword = value;
                OnPropertyChanged();
            }
        }

        // ======================
        // COMANDOS
        // ======================
        public ICommand GuardarSaldoFijoCommand { get; }
        public ICommand CambiarPasswordCommand { get; }

        // ======================
        // CONSTRUCTOR
        // ======================
        public ConfiguracionViewModel()
        {
            _api = new ApiService();

            NombreUsuario = SessionManager.GetUsuarioNombre();

            GuardarSaldoFijoCommand = new Command(async () => await GuardarSaldoFijo());
            CambiarPasswordCommand = new Command(async () => await CambiarPassword());
        }

        // ======================
        // GUARDAR SALDO FIJO
        // ======================
        private async Task GuardarSaldoFijo()
        {
            if (!decimal.TryParse(
                    SaldoFijo?.Replace(",", "."),
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out decimal nuevoSaldo))
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    "Saldo inválido.",
                    "OK");
                return;
            }

            if (nuevoSaldo < 0)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    "El saldo fijo no puede ser negativo.",
                    "OK");
                return;
            }

            var success = await _api.ActualizarSaldoFijo(nuevoSaldo);
            if (!success)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    "No se pudo actualizar el saldo fijo.",
                    "OK");
                return;
            }

            await Application.Current.MainPage.DisplayAlert(
                "Éxito",
                "Saldo fijo actualizado.",
                "OK"
            );

            await Shell.Current.GoToAsync("///Inicio");
        }

        // ======================
        // CAMBIAR PASSWORD
        // ======================
        private async Task CambiarPassword()
        {
            if (string.IsNullOrWhiteSpace(NuevaPassword) ||
                string.IsNullOrWhiteSpace(ConfirmarPassword))
                return;

            if (NuevaPassword != ConfirmarPassword)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    "Las contraseñas no coinciden.",
                    "OK");
                return;
            }

            var success = await _api.CambiarPassword(NuevaPassword);
            if (!success)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    "No se pudo cambiar la contraseña.",
                    "OK");
                return;
            }

            NuevaPassword = string.Empty;
            ConfirmarPassword = string.Empty;

            await Application.Current.MainPage.DisplayAlert(
                "Éxito",
                "Contraseña actualizada correctamente.",
                "OK"
            );
        }
    }
}
