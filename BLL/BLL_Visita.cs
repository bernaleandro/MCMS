using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Visita
    {
        private DAL_Visita objDAL = new DAL_Visita();

        public List<Visita> ToList(int IDVisita)
        {
            return objDAL.ToList(IDVisita);
        }

        public int Agregar(Visita objVis)
        {
            return objDAL.Agregar(objVis);
        }
    }
}
