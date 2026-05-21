using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IUsuario
    {
        int IDUsuario { get; } 
        string Email { get; set; }
        string Clave { get; set; }
        string Permisos { get; set; }
        string Lenguage { get; set; }
    }
}
