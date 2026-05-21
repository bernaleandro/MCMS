using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Bitacora
    {
        private DAL_Bitacora objDAL = new DAL_Bitacora();

        public List<Bitacora> ToList()
        {
            return objDAL.ToList();
        }

        public int Registrar(Bitacora objBit)
        {
            return objDAL.Registrar(objBit);
        }
    }
}
