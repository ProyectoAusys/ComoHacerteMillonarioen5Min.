using Microsoft.Maui.Storage;
using PROYECTOBURRITOS.Models;

namespace PROYECTOBURRITOS.Helpers
{
    public static class SessionManager
    {
        // Claves centralizadas (regla de oro)
        private const string KEY_TOKEN = "token";
        private const string KEY_USUARIO_ID = "usuarioId";
        private const string KEY_USUARIO_NOMBRE = "usuarioNombre";

        // =========================
        // GUARDAR SESIÓN
        // =========================
        public static void SaveSession(LoginResponse response)
        {
            Preferences.Set(KEY_TOKEN, response.Token);
            Preferences.Set(KEY_USUARIO_ID, response.UsuarioId);
            Preferences.Set(KEY_USUARIO_NOMBRE, response.Nombre);
        }

        // =========================
        // OBTENER DATOS DE SESIÓN
        // =========================
        public static string GetToken()
            => Preferences.Get(KEY_TOKEN, string.Empty);

        public static int GetUsuarioId()
            => Preferences.Get(KEY_USUARIO_ID, 0);

        public static string GetUsuarioNombre()
            => Preferences.Get(KEY_USUARIO_NOMBRE, "Usuario");

        // =========================
        // ESTADO DE SESIÓN
        // =========================
        public static bool IsLogged()
            => !string.IsNullOrEmpty(GetToken()) && GetUsuarioId() > 0;

        // =========================
        // CERRAR SESIÓN
        // =========================
        public static void Logout()
        {
            Preferences.Remove(KEY_TOKEN);
            Preferences.Remove(KEY_USUARIO_ID);
            Preferences.Remove(KEY_USUARIO_NOMBRE);
            Preferences.Remove("GastosFijosCompletados");
        }
    }
}
