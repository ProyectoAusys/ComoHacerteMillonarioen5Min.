using System.Globalization;
using System.Windows.Input;
using Microsoft.Maui.Storage;
using PROYECTOBURRITOS.Services;
using PROYECTOBURRITOS.Helpers;

namespace PROYECTOBURRITOS.ViewModels
{
    public class NuevoIngresoViewModel : BindableObject
    {
        private readonly ApiService _api;

        // ======================
        // PROPIEDADES
        // ======================

        public string Nombre { get; set; }
        public string Cantidad { get; set; }

        // ======================
        // COMANDOS
        // ======================

        public ICommand GuardarCommand { get; }
        public ICommand CancelCommand { get; }

        // ======================
        // CONSTRUCTOR
        // ======================

        public NuevoIngresoViewModel()
        {
            _api = new ApiService();

            // Guarda el ingreso y regresa al Inicio
            GuardarCommand = new Command(async () => await Guardar());

            // Cancela y regresa al Inicio del Shell
            CancelCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("///Inicio");
            });
        }

        // ======================
        // GUARDAR INGRESO
        // ======================

        private async Task Guardar()
        {
            // Validación básica del monto
            if (string.IsNullOrWhiteSpace(Cantidad))
                return;

            var texto = Cantidad.Replace(",", ".");

            if (!decimal.TryParse(
                texto,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal monto))
                return;

            if (monto <= 0)
                return;

            int usuarioId = SessionManager.GetUsuarioId();
            if (usuarioId <= 0)
                return;

            // Guarda el ingreso en la API
            var success = await _api.CrearIngreso(usuarioId, monto, Nombre);
            if (!success)
                return;

            // Suma el ingreso al saldo calculado
            double saldo = Preferences.Get("SaldoCalculado", 0.0);
            saldo += (double)monto;
            Preferences.Set("SaldoCalculado", saldo);

            // Regresa al Inicio del menú lateral
            await Shell.Current.GoToAsync("///Inicio");
        }
    }
}
