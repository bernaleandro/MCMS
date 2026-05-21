using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Idioma
    {
        private int _IDIdioma;
        public int IDIdioma
        {
            get { return _IDIdioma; }
            set { _IDIdioma = value; }
        }

        private string _NombreIdioma;
        public string NombreIdioma
        {
            get { return _NombreIdioma; }
            set { _NombreIdioma = value; }
        }

        private string _CultureInfo;
        public string CultureInfo
        {
            get { return _CultureInfo; }
            set { _CultureInfo = value; }
        }
    }

}
