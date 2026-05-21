using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Observaciones
    {
        private DAL_Observaciones objDAL = new DAL_Observaciones();

        public List<Observaciones> ToList(int IDFicha)
        {
            return objDAL.ToList(IDFicha);
        }

        public int Agregar(Observaciones objObs)
        {
            return objDAL.Agregar(objObs); 
        }

        public bool Eliminar(Observaciones objObs)
        {
            return objDAL.Eliminar(objObs);
        }
    }
}
