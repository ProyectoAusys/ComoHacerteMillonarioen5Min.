namespace PROYECTOBURRITOS.Models
{
    public class Gasto
    {
        public int GastoID { get; set; }
        public int UsuarioID { get; set; }
        public decimal Monto { get; set; }
        public string TipoGasto { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}
