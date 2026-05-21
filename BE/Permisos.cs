using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Permisos
    {
        private int _IDPermiso;
        public int IDPermiso
        {
            get { return _IDPermiso; }
            set { _IDPermiso = value; }
        }

        private bool _SoloLectura;
        public bool SoloLectura
        {
            get { return _SoloLectura; }
            set { _SoloLectura = value; }
        }

        private Rol _objRol;
        public Rol objRol
        {
            get { return _objRol; }
            set { _objRol = value; }
        }

        private Patentes _objPatentes;
        public Patentes objPatentes
        {
            get { return _objPatentes; }
            set { _objPatentes = value; }
        }
    }

}
