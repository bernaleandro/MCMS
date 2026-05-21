using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Visita
    {
        private int _IDVisita;
        public int IDVisita
        {
            get { return _IDVisita; }
            set { _IDVisita = value; }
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

        private string _Motivo;
        public string Motivo
        {
            get { return _Motivo; }
            set { _Motivo = value; }
        }

        private DateTime _FechaRegistro;
        public DateTime FechaRegistro
        {
            get { return _FechaRegistro; }
            set { _FechaRegistro = value; }
        }
    }
}
