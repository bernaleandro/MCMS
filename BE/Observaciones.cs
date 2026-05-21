using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Observaciones
    {
        private int _IDObservaciones;
        public int IDObservaciones
        {
            get { return _IDObservaciones; }
            set { _IDObservaciones = value; }
        }

        private string _Tipo;
        public string Tipo
        {
            get { return _Tipo; }
            set { _Tipo = value; }
        }

        private string _Nombre;
        public string Nombre
        {
            get { return _Nombre; }
            set { _Nombre = value; }
        }

        private Ficha_Medica _objFicha;
        public Ficha_Medica objFicha
        {
            get { return _objFicha; }
            set { _objFicha = value; }
        }
    }

}
