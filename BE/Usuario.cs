using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Interfaces;

namespace BE
{
    public class Usuario : Persona
    {
        private int _IDUsuario;
        public int IDUsuario
        {
            get { return _IDUsuario; }
            set { _IDUsuario = value; }
        }

        private string _Clave;
        public string Clave
        {
            get { return _Clave; }
            set { _Clave = value; }
        }

        private Rol _objRol;
        public Rol objRol
        {
            get { return _objRol; }
            set { _objRol = value; }
        }

        private bool _Estado;
        public bool Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }

        private int _IntentosFallidos;
        public int IntentosFallidos
        {
            get { return _IntentosFallidos; }
            set { _IntentosFallidos = value; }
        }

        private bool _Profesional;
        public bool Profesional
        {
            get { return _Profesional; }
            set { _Profesional = value; }
        }

        private string _FechaRegistro;
        public string FechaRegistro
        {
            get { return _FechaRegistro; }
            set { _FechaRegistro = value; }
        }

        private string _DVH;
        public string DVH
        {
            get { return _DVH; }
            set { _DVH = value; }
        }
    }

}
