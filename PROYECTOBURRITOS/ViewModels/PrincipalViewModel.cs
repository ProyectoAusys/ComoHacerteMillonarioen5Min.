using PROYECTOBURRITOS.Models;
using PROYECTOBURRITOS.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using PROYECTOBURRITOS.Helpers;
using Microsoft.Maui.ApplicationModel;

namespace PROYECTOBURRITOS.ViewModels
{
    public class PrincipalViewModel : BindableObject
    {
        private readonly ApiService _api;
        private string _ultimoEstadoMostrado = "Normal";

        // ======================
        // MOVIMIENTOS
        // ======================
        public ObservableCollection<Movimiento> Movimientos { get; } = new();
        private List<Movimiento> TodosLosMovimientos { get; } = new();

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
        // SALDO
        // ======================
        private decimal _saldo;
        public decimal Saldo
        {
            get => _saldo;
            set { _saldo = value; OnPropertyChanged(); }
        }

        // ======================
        // FILTROS
        // ======================
        private TipoMovimientoFiltro _filtroTipo = TipoMovimientoFiltro.Todos;
        public TipoMovimientoFiltro FiltroTipo
        {
            get => _filtroTipo;
            set
            {
                if (_filtroTipo == value) return;
                _filtroTipo = value;
                OnPropertyChanged();
                AplicarFiltros();
            }
        }

        private RangoMontoFiltro _filtroMonto = RangoMontoFiltro.Todos;
        public RangoMontoFiltro FiltroMonto
        {
            get => _filtroMonto;
            set
            {
                if (_filtroMonto == value) return;
                _filtroMonto = value;
                OnPropertyChanged();
                AplicarFiltros();
            }
        }

        // ======================
        // UI
        // ======================
        public ICommand LimpiarFiltrosCommand { get; }
        public ICommand AbrirSaludFinancieraCommand { get; }

        private bool _mostrarLinkSalud;
        public bool MostrarLinkSaludFinanciera
        {
            get => _mostrarLinkSalud;
            set { _mostrarLinkSalud = value; OnPropertyChanged(); }
        }

        // ======================
        // CONSTRUCTOR
        // ======================
        public PrincipalViewModel()
        {
            _api = new ApiService();

            AbrirSaludFinancieraCommand = new Command(async () =>
            {
                await Launcher.OpenAsync(
                    new Uri("https://www.youtube.com/@MiSaludFinanciera")
                );
            });

            LimpiarFiltrosCommand = new Command(() =>
            {
                FiltroTipo = TipoMovimientoFiltro.Todos;
                FiltroMonto = RangoMontoFiltro.Todos;
            });
        }

        // ======================
        // CARGA PRINCIPAL (ÚNICA)
        // ======================
        public async Task CargarDatos()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                int usuarioId = SessionManager.GetUsuarioId();
                if (usuarioId == 0) return;

                // ===== BACKEND ES LA VERDAD =====
                var estadoSaldo = await _api.ObtenerSaldoActual();
                var ingresos = await _api.ObtenerIngresos(usuarioId);
                var gastos = await _api.ObtenerGastos(usuarioId);
                var gastosFijos = await _api.ObtenerGastosFijos(usuarioId);

                Saldo = Math.Max(0, estadoSaldo.SaldoActual);

                TodosLosMovimientos.Clear();

                // INGRESOS NORMALES
                foreach (var i in ingresos)
                {
                    TodosLosMovimientos.Add(new Movimiento
                    {
                        Descripcion = i.TipoIngreso,
                        Monto = i.Monto,
                        Fecha = i.Fecha,
                        EsIngreso = true
                    });
                }

                // GASTOS NORMALES
                foreach (var g in gastos)
                {
                    TodosLosMovimientos.Add(new Movimiento
                    {
                        Descripcion = g.TipoGasto,
                        Monto = g.Monto,
                        Fecha = g.Fecha,
                        EsIngreso = false
                    });
                }

                // SALDO FIJO (INFORMATIVO)
                TodosLosMovimientos.Add(new Movimiento
                {
                    Descripcion = "Saldo fijo mensual",
                    Monto = estadoSaldo.SaldoFijo,
                    Fecha = DateTime.Now,
                    EsIngreso = true
                });

                // GASTOS FIJOS (UN SOLO MOVIMIENTO)
                decimal totalGastosFijos = gastosFijos.Sum(g => g.Monto);
                if (totalGastosFijos > 0)
                {
                    TodosLosMovimientos.Add(new Movimiento
                    {
                        Descripcion = "Gastos fijos mensuales",
                        Monto = totalGastosFijos,
                        Fecha = DateTime.Now,
                        EsIngreso = false
                    });
                }

                AplicarFiltros();

                // ===== ESTADO =====
                string estado =
                     totalGastosFijos > estadoSaldo.SaldoFijo ? "Excedido" :
                     Saldo <= estadoSaldo.SaldoFijo * 0.25m ? "Critico" :
                     Saldo <= estadoSaldo.SaldoFijo * 0.5m ? "Bajo" :
                     "Normal";


                MostrarLinkSaludFinanciera =
                    estado == "Bajo" || estado == "Critico" || estado == "Excedido";

                if (estado != _ultimoEstadoMostrado)
                {
                    _ultimoEstadoMostrado = estado;

                    if (estado == "Bajo")
                        await MostrarToast("⚠ Tu saldo está bajo.");
                    else if (estado == "Critico")
                        await MostrarToast("🚨 Tu saldo es crítico.");
                    else if (estado == "Excedido")
                        await MostrarToast("❌ Tus gastos superan tu saldo fijo.");
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage
                    .DisplayAlert("Error", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        // ======================
        // FILTROS
        // ======================
        private void AplicarFiltros()
        {
            IEnumerable<Movimiento> query = TodosLosMovimientos;

            query = FiltroTipo switch
            {
                TipoMovimientoFiltro.Ingresos => query.Where(m => m.EsIngreso),
                TipoMovimientoFiltro.Gastos => query.Where(m => !m.EsIngreso),
                _ => query
            };

            query = FiltroMonto switch
            {
                RangoMontoFiltro.De0a100 => query.Where(m => m.Monto <= 100),
                RangoMontoFiltro.De100a500 => query.Where(m => m.Monto > 100 && m.Monto <= 500),
                RangoMontoFiltro.De500a1000 => query.Where(m => m.Monto > 500 && m.Monto <= 1000),
                RangoMontoFiltro.De1000a5000 => query.Where(m => m.Monto > 1000 && m.Monto <= 5000),
                RangoMontoFiltro.MasDe5000 => query.Where(m => m.Monto > 5000),
                _ => query
            };

            Movimientos.Clear();
            foreach (var m in query.OrderByDescending(m => m.Fecha))
                Movimientos.Add(m);
        }

        // ======================
        // TOAST
        // ======================
        private async Task MostrarToast(string mensaje)
        {
            var toast = Toast.Make(mensaje, ToastDuration.Long, 14);
            await toast.Show();
        }
    }
}
