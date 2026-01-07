using PROYECTOBURRITOS.Models;
using PROYECTOBURRITOS.Services;
using Microcharts;
using SkiaSharp;
using System.Windows.Input;

namespace PROYECTOBURRITOS.ViewModels
{
    public class ResumenMensualViewModel : BindableObject
    {
        private readonly ApiService _api;

        public ResumenDto Resumen
        {
            get => _resumen;
            set { _resumen = value; OnPropertyChanged(); }
        }
        private ResumenDto _resumen = new();

        public Chart Grafica
        {
            get => _grafica;
            set { _grafica = value; OnPropertyChanged(); }
        }
        private Chart _grafica;

        public ICommand FiltroDiaCommand { get; }
        public ICommand FiltroSemanaCommand { get; }
        public ICommand FiltroMesCommand { get; }

        public ResumenMensualViewModel()
        {
            _api = new ApiService();

            FiltroDiaCommand = new Command(async () => await CargarDia());
            FiltroSemanaCommand = new Command(async () => await CargarSemana());
            FiltroMesCommand = new Command(async () => await CargarMes());

            _ = CargarMes();
        }

        private async Task CargarMes()
        {
            var hoy = DateTime.Today;
            await CargarResumen(
                new DateTime(hoy.Year, hoy.Month, 1),
                new DateTime(hoy.Year, hoy.Month, DateTime.DaysInMonth(hoy.Year, hoy.Month))
            );
        }

        private async Task CargarSemana()
        {
            var hoy = DateTime.Today;

            int diff = (7 + (hoy.DayOfWeek - DayOfWeek.Monday)) % 7;
            var inicio = hoy.AddDays(-diff);
            var fin = inicio.AddDays(7).AddTicks(-1);

            await CargarResumen(inicio, fin);
        }


        private async Task CargarDia()
        {
            var hoy = DateTime.Today;

            var desde = hoy;
            var hasta = hoy.AddDays(1).AddTicks(-1);

            await CargarResumen(desde, hasta);
        }


        private async Task CargarResumen(DateTime desde, DateTime hasta)
        {
            Resumen = await _api.ObtenerResumen(desde, hasta)
                      ?? new ResumenDto();

            Resumen.Mes ??= $"{desde:yyyy-MM}";

            var puntos = await _api.ObtenerGrafica(desde, hasta, "balance");
            ConstruirGrafica(puntos);
        }

        private void ConstruirGrafica(List<PuntoGraficaDto> puntos)
        {
            if (puntos == null || puntos.Count == 0)
            {
                Grafica = null;
                return;
            }

            var entries = new List<ChartEntry>();

            foreach (var p in puntos)
            {
                entries.Add(new ChartEntry((float)p.Ingresos)
                {
                    Label = p.Label,
                    ValueLabel = p.Ingresos.ToString("0"),
                    Color = SKColor.Parse("#4CAF50")
                });

                entries.Add(new ChartEntry((float)p.Gastos)
                {
                    Label = p.Label,
                    ValueLabel = p.Gastos.ToString("0"),
                    Color = SKColor.Parse("#F44336")
                });
            }

            Grafica = new LineChart
            {
                Entries = entries,
                LineSize = 4,
                PointMode = PointMode.Circle,
                PointSize = 8,
                LabelTextSize = 28,
                BackgroundColor = SKColors.Transparent
            };
        }
    }
}
