using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Profesional
    {
        private int _IDProfesional;
        public int IDProfesional
        {
            get { return _IDProfesional; }
            set { _IDProfesional = value; }
        }

        private string _Especialidad;
        public string Especialidad
        {
            get { return _Especialidad; }
            set { _Especialidad = value; }
        }

        private string _Consultorio;
        public string Consultorio
        {
            get { return _Consultorio; }
            set { _Consultorio = value; }
        }

        private string _Matricula;
        public string Matricula
        {
            get { return _Matricula; }
            set { _Matricula = value; }
        }

        private Usuario _objUsuario;
        public Usuario objUsuario
        {
            get { return _objUsuario; }
            set { _objUsuario = value; }
        }
    }
}
