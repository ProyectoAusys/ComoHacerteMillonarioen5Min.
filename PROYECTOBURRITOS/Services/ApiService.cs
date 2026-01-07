using PROYECTOBURRITOS.Helpers;
using PROYECTOBURRITOS.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace PROYECTOBURRITOS.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        public ApiService()
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri("https://dressy-servilely-joleen.ngrok-free.dev/"),
                Timeout = TimeSpan.FromSeconds(20)
            };
        }

        // =====================
        // LOGIN
        // =====================
        public async Task<LoginResponse?> LoginAsync(string usuario, string pass)
        {
            try
            {
                ClearAuthorizationHeader();

                var res = await _http.PostAsJsonAsync("api/Usuarios/login", new
                {
                    nombreUsuario = usuario,
                    contraseña = pass
                });

                if (!res.IsSuccessStatusCode)
                    return null;

                return await res.Content.ReadFromJsonAsync<LoginResponse>();
            }
            catch
            {
                return null;
            }
        }

        // =====================
        // REGISTRO (solo saldo fijo)
        // =====================
        public async Task<LoginResponse?> Register(string usuario, string pass, decimal saldoFijo)
        {
            try
            {
                ClearAuthorizationHeader();

                var res = await _http.PostAsJsonAsync("api/Usuarios/register", new
                {
                    nombreUsuario = usuario,
                    contraseña = pass,
                    saldoFijo
                });

                if (!res.IsSuccessStatusCode)
                    return null;

                return await res.Content.ReadFromJsonAsync<LoginResponse>();
            }
            catch
            {
                return null;
            }
        }

        // =====================
        // INGRESOS (variables)
        // =====================
        public async Task<List<Ingreso>> ObtenerIngresos(int usuarioId)
        {
            try
            {
                AddAuthorizationHeader();

                return await _http.GetFromJsonAsync<List<Ingreso>>(
                    $"api/Ingresos/{usuarioId}"
                ) ?? new();
            }
            catch
            {
                return new();
            }
        }

        public async Task<bool> CrearIngreso(int usuarioId, decimal monto, string tipo)
        {
            try
            {
                AddAuthorizationHeader();

                var res = await _http.PostAsJsonAsync("api/Ingresos/crear", new
                {
                    usuarioID = usuarioId,
                    tipoIngreso = tipo,
                    monto,
                    fecha = DateTime.Now
                });

                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =====================
        // GASTOS (variables)
        // =====================
        public async Task<List<Gasto>> ObtenerGastos(int usuarioId)
        {
            try
            {
                AddAuthorizationHeader();

                return await _http.GetFromJsonAsync<List<Gasto>>(
                    $"api/Gastos/{usuarioId}"
                ) ?? new();
            }
            catch
            {
                return new();
            }
        }

        public async Task<bool> CrearGasto(int usuarioId, decimal monto, string tipoGasto)
        {
            try
            {
                AddAuthorizationHeader();

                var res = await _http.PostAsJsonAsync("api/Gastos/crear", new
                {
                    UsuarioID = usuarioId,
                    TipoGasto = tipoGasto,
                    Monto = monto,
                    Observaciones = ""
                });

                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =====================
        // GASTOS FIJOS 
        // =====================
        public async Task<bool> GuardarGastosFijos(List<GastoFijo> gastos)
        {
            try
            {
                AddAuthorizationHeader();

                var res = await _http.PostAsJsonAsync(
                    "api/GastosFijos/guardar",
                    gastos
                );

                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<GastoFijo>> ObtenerGastosFijos(int usuarioId)
        {
            try
            {
                AddAuthorizationHeader();

                return await _http.GetFromJsonAsync<List<GastoFijo>>(
                    $"api/GastosFijos/{usuarioId}"
                ) ?? new();
            }
            catch
            {
                return new();
            }
        }

        // =====================
        // SALDO REAL (NUEVO Y OFICIAL)
        // =====================
        public async Task<EstadoSaldoResponse?> ObtenerSaldoActual()
        {
            try
            {
                AddAuthorizationHeader();

                var res = await _http.GetAsync("api/Usuarios/saldo-actual");

                if (!res.IsSuccessStatusCode)
                    return null;

                return await res.Content.ReadFromJsonAsync<EstadoSaldoResponse>();
            }
            catch
            {
                return null;
            }
        }

        // =====================
        //  LEGACY (puedes eliminar luego)
        // =====================
        public async Task<EstadoSaldoResponse?> ObtenerEstadoSaldo()
        {
            try
            {
                AddAuthorizationHeader();

                var res = await _http.GetAsync("api/Usuarios/estado-saldo");

                if (!res.IsSuccessStatusCode)
                    return null;

                return await res.Content.ReadFromJsonAsync<EstadoSaldoResponse>();
            }
            catch
            {
                return null;
            }
        }

        // =====================
        // ACTUALIZAR SALDO FIJO
        // =====================
        public async Task<bool> ActualizarSaldoFijo(decimal saldoFijo)
        {
            try
            {
                AddAuthorizationHeader();

                var res = await _http.PutAsJsonAsync(
                    "api/Usuarios/saldo-fijo",
                    new { saldoFijo }
                );

                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =====================
        // CAMBIAR PASSWORD
        // =====================
        public async Task<bool> CambiarPassword(string nuevaPassword)
        {
            try
            {
                AddAuthorizationHeader();

                var res = await _http.PutAsJsonAsync(
                    "api/Usuarios/cambiar-password",
                    new { nuevaPassword }
                );

                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // =====================
        // RESUMEN / GRÁFICAS
        // (no se tocan aquí)
        // =====================
        public async Task<ResumenDto?> ObtenerResumen(DateTime from, DateTime to)
        {
            try
            {
                AddAuthorizationHeader();

                string url =
                    $"api/Resumen?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}";

                var res = await _http.GetAsync(url);

                if (!res.IsSuccessStatusCode)
                    return null;

                return await res.Content.ReadFromJsonAsync<ResumenDto>();
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<PuntoGraficaDto>> ObtenerGrafica(
            DateTime from,
            DateTime to,
            string tipo)
        {
            try
            {
                AddAuthorizationHeader();

                string url =
                    $"api/Resumen/grafica?from={from:yyyy-MM-dd}&to={to:yyyy-MM-dd}&tipo={tipo}";

                return await _http.GetFromJsonAsync<List<PuntoGraficaDto>>(url)
                    ?? new();
            }
            catch
            {
                return new();
            }
        }

        // =====================
        // JWT helpers
        // =====================
        private void AddAuthorizationHeader()
        {
            var token = SessionManager.GetToken();
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        private void ClearAuthorizationHeader()
        {
            _http.DefaultRequestHeaders.Authorization = null;
        }
    }
}
