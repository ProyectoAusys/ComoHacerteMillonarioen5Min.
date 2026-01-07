using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTOBURRITOS.Models
{
    public class Ingreso
    {
        public int IngresoID { get; set; }
        public int UsuarioID { get; set; }
        public decimal Monto { get; set; }
        public string TipoIngreso { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}

