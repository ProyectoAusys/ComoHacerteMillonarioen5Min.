using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Storage;
using PROYECTOBURRITOS.Helpers;
using PROYECTOBURRITOS.Services;
using PROYECTOBURRITOS.Views;

namespace PROYECTOBURRITOS.ViewModels
{
    public class GastosFijosViewModel : BindableObject
    {
        private readonly ApiService _api;
        private int _usuarioId;

        // ======================
        // BUSY
        // ======================
        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy == value) return;
                _isBusy = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsNotBusy));
            }
        }

        public bool IsNotBusy => !IsBusy;

        // ======================
        // DATOS
        // ======================
        public ObservableCollection<GastoFijo> Gastos { get; }

        public decimal Total => Gastos.Sum(x => x.Monto);

        // ======================
        // COMMANDS
        // ======================
        public ICommand AgregarCommand { get; }
        public ICommand GuardarCommand { get; }

        public GastosFijosViewModel()
        {
            _api = new ApiService();

            Gastos = new ObservableCollection<GastoFijo>();
            Gastos.CollectionChanged += (_, __) => OnPropertyChanged(nameof(Total));

            // ----------------------
            // AGREGAR
            // ----------------------
            AgregarCommand = new Command(() =>
            {
                if (_usuarioId > 0 && IsNotBusy)
                    Agregar("Otro", _usuarioId);
            });

            // ----------------------
            // GUARDAR (PROTEGIDO)
            // ----------------------
            GuardarCommand = new Command(async () =>
            {
                if (IsBusy) return;
                IsBusy = true;

                try
                {
                    if (_usuarioId <= 0)
                    {
                        await Application.Current.MainPage.DisplayAlert(
                            "Error",
                            "Sesión no válida. Inicie sesión nuevamente.",
                            "OK");
                        return;
                    }

                    var ok = await _api.GuardarGastosFijos(Gastos.ToList());

                    if (!ok)
                    {
                        await Application.Current.MainPage.DisplayAlert(
                            "Error",
                            "No se pudieron guardar los gastos fijos",
                            "OK");
                        return;
                    }

                    Preferences.Set("GastosFijosCompletos", true);

                    Application.Current.MainPage = new NavigationPage(new MainPage());
                }
                finally
                {
                    IsBusy = false;
                }
            });
        }

        // ======================
        // INIT
        // ======================
        public void Inicializar()
        {
            _usuarioId = SessionManager.GetUsuarioId();

            Gastos.Clear();

            int idParaUI = _usuarioId;

            Agregar("Renta", idParaUI);
            Agregar("Agua", idParaUI);
            Agregar("Luz", idParaUI);
            Agregar("Gas", idParaUI);
            Agregar("Comida", idParaUI);

            OnPropertyChanged(nameof(Total));
        }

        // ======================
        // HELPERS
        // ======================
        private void Agregar(string nombre, int userId)
        {
            var gasto = new GastoFijo
            {
                UsuarioID = userId,
                Nombre = nombre,
                MontoTexto = "0"
            };

            gasto.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(GastoFijo.Monto))
                    OnPropertyChanged(nameof(Total));
            };

            Gastos.Add(gasto);
        }
    }
}
