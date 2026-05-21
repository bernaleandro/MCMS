using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Control_Turnos
    {
        private int _IDTurno;
        public int IDTurno
        {
            get { return _IDTurno; }
            set { _IDTurno = value; }
        }

        private string _Paciente;
        public string Paciente
        {
            get { return _Paciente; }
            set { _Paciente = value; }
        }

        private string _Profesional;
        public string Profesional
        {
            get { return _Profesional; }
            set { _Profesional = value; }
        }

        private string _Estado;
        public string Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }

        private DateTime _FechaTurno;
        public DateTime FechaTurno
        {
            get { return _FechaTurno; }
            set { _FechaTurno = value; }
        }

        private DateTime _FechaRegistro;
        public DateTime FechaRegistro
        {
            get { return _FechaRegistro; }
            set { _FechaRegistro = value; }
        }
    }

}
