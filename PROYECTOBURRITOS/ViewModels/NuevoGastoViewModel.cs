using System.Windows.Input;
using Microsoft.Maui.Storage;
using PROYECTOBURRITOS.Helpers;
using PROYECTOBURRITOS.Services;

namespace PROYECTOBURRITOS.ViewModels
{
    public class NuevoGastoViewModel : BindableObject
    {
        private readonly ApiService _api;

        private string _nombre;
        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; OnPropertyChanged(); }
        }

        private string _cantidad;
        public string Cantidad
        {
            get => _cantidad;
            set { _cantidad = value; OnPropertyChanged(); }
        }

        public ICommand GuardarCommand { get; }
        public ICommand CancelCommand { get; }

        public NuevoGastoViewModel()
        {
            _api = new ApiService();

            GuardarCommand = new Command(async () => await Guardar());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync("///Inicio"));
        }

        private async Task Guardar()
        {
            Cantidad = Cantidad?.Replace(",", ".");

            if (string.IsNullOrWhiteSpace(Nombre) ||
                !decimal.TryParse(
                    Cantidad,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out decimal monto) ||
                monto <= 0)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    "Datos inválidos",
                    "OK");
                return;
            }

            int usuarioId = SessionManager.GetUsuarioId();
            if (usuarioId <= 0)
                return;

            var success = await _api.CrearGasto(usuarioId, monto, Nombre);

            if (!success)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Saldo insuficiente",
                    "No puedes registrar un gasto mayor a tu saldo disponible.",
                    "OK");
                return;
            }

            await Shell.Current.GoToAsync("///Inicio");
        }
    }
}
