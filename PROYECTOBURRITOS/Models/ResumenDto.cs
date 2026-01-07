using System.Text.Json.Serialization;

namespace PROYECTOBURRITOS.Models
{
    public class ResumenDto
    {
        // Si tu API manda "mes", esto se llena solo.
        // Si tu API NO manda "mes", igual compila y tú lo puedes asignar desde el ViewModel.
        [JsonPropertyName("mes")]
        public string? Mes { get; set; }

        [JsonPropertyName("totalIngresos")]
        public decimal TotalIngresos { get; set; }

        [JsonPropertyName("totalGastos")]
        public decimal TotalGastos { get; set; }

        [JsonPropertyName("saldoFinal")]
        public decimal SaldoFinal { get; set; }

        [JsonPropertyName("estado")]
        public string? Estado { get; set; }
    }
}
