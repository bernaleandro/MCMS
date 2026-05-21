using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Paciente : Persona
    {
        private int _IDPaciente;
        public int IDPaciente
        {
            get { return _IDPaciente; }
            set { _IDPaciente = value; }
        }

        private string _ObraSocial;
        public string ObraSocial
        {
            get { return _ObraSocial; }
            set { _ObraSocial = value; }
        }

        private string _Direccion;
        public string Direccion
        {
            get { return _Direccion; }
            set { _Direccion = value; }
        }

        private Ficha_Medica _objFicha;
        public Ficha_Medica objFicha
        {
            get { return _objFicha; }
            set { _objFicha = value; }
        }
    }
}
