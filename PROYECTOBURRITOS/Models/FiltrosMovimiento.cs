using System.ComponentModel;


namespace PROYECTOBURRITOS.Models
{
    public enum TipoMovimientoFiltro
    {
        Todos,
        Ingresos,
        Gastos
    }

    public enum RangoMontoFiltro
    {
        [Description("Todos")]
        Todos,

        [Description("$0 - $100")]
        De0a100,

        [Description("$100 - $500")]
        De100a500,

        [Description("$500 - $1,000")]
        De500a1000,

        [Description("$1,000 - $5,000")]
        De1000a5000,

        [Description("$5,000 o más")]
        MasDe5000
    }
}

