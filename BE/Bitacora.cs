using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Bitacora
    {
        private DateTime _FechaRegistro;
        public DateTime FechaRegistro
        {
            get { return _FechaRegistro; }
            set { _FechaRegistro = value; }
        }

        private string _Modulo;
        public string Modulo
        {
            get { return _Modulo; }
            set { _Modulo = value; }
        }

        private string _Accion;
        public string Accion
        {
            get { return _Accion; }
            set { _Accion = value; }
        }

        private int _Criticidad;
        public int Criticidad
        {
            get { return _Criticidad; }
            set { _Criticidad = value; }
        }

        private Usuario _objUsuario;
        public Usuario objUsuario
        {
            get { return _objUsuario; }
            set { _objUsuario = value; }
        }
    }

}
