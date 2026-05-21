using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Manager
    {
        private Usuario _objUsuario;
        public Usuario objUsuario
        {
            get { return _objUsuario; }
            set { _objUsuario = value; }
        }

        private Idioma _objIdioma;
        public Idioma objIdioma
        {
            get { return _objIdioma; }
            set { _objIdioma = value; }
        }
    }
}
