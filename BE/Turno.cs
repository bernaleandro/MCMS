using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Turno
    {
        private int _IDTurno;
        public int IDTurno
        {
            get { return _IDTurno; }
            set { _IDTurno = value; }
        }

        private DateTime _Fecha;
        public DateTime Fecha
        {
            get { return _Fecha; }
            set { _Fecha = value; }
        }

        private string _Motivo;
        public string Motivo
        {
            get { return _Motivo; }
            set { _Motivo = value; }
        }

        private decimal _Precio;
        public decimal Precio
        {
            get { return _Precio; }
            set { _Precio = value; }
        }

        private string _Atencion;
        public string Atencion
        {
            get { return _Atencion; }
            set { _Atencion = value; }
        }

        private string _Estado;
        public string Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }

        private Paciente _objPaciente;
        public Paciente objPaciente
        {
            get { return _objPaciente; }
            set { _objPaciente = value; }
        }

        private Profesional _objProfesional;
        public Profesional objProfesional
        {
            get { return _objProfesional; }
            set { _objProfesional = value; }
        }
    }
}
