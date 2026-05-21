using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Ficha_Medica
    {
        private int _IDFicha;
        public int IDFicha
        {
            get { return _IDFicha; }
            set { _IDFicha = value; }
        }

        private decimal _Altura;
        public decimal Altura
        {
            get { return _Altura; }
            set { _Altura = value; }
        }

        private decimal _Peso;
        public decimal Peso
        {
            get { return _Peso; }
            set { _Peso = value; }
        }

        private string _TipoSangre;
        public string TipoSangre
        {
            get { return _TipoSangre; }
            set { _TipoSangre = value; }
        }

        private string _FechaRegistro;
        public string FechaRegistro
        {
            get { return _FechaRegistro; }
            set { _FechaRegistro = value; }
        }
    }
}
