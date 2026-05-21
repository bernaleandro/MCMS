using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Seguridad_Servicios.Patron_Composite
{
    public enum TipoPermiso
    {
        Default,
        PatentesFamilias,
        PatentesUsuarios,
        Usuarios,
        Profesionales,
        Pacientes,
        Agenda,
        CrearTurno,
    }
}
