namespace PROYECTOBURRITOS.Models
{
    public class Movimiento
    {
        public string Descripcion { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; }
        public bool EsIngreso { get; set; }
    }
}
