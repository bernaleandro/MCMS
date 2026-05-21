using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Patentes
    {
        private int _IDPatente;
        public int IDPatente
        {
            get { return _IDPatente; }
            set { _IDPatente = value; }
        }

        private string _NombrePatente;
        public string NombrePatente
        {
            get { return _NombrePatente; }
            set { _NombrePatente = value; }
        }
    }
}
