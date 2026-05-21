using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Control_Turnos
    {
        private DAL_Control_Turnos objDAL = new DAL_Control_Turnos();

        public List<Control_Turnos> ToList()
        {
            return objDAL.ToList();
        }

        public int Registrar(Control_Turnos objCon)
        {
            return objDAL.Registrar(objCon);
        }
    }
}
