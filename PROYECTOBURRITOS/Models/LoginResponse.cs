using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROYECTOBURRITOS.Models
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public int UsuarioId { get; set; }
        public string Nombre { get; set; }
    }
}

