using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BLL
{
    public class BLL_Centro
    {
        private DAL_Centro objDAL = new DAL_Centro();

        public Centro Datos()
        {
            return objDAL.Datos();
        }

        public bool Modificar(Centro centro)
        {
            return objDAL.Modificar(centro);
        }
    }
}
